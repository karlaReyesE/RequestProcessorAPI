using RequestProcessor.DATA;
using RequestProcessor.OBJ;
using Microsoft.Extensions.Logging;
using RequestProcessor.Business.Utils;
using System.Text.Json;

namespace RequestProcessor.Business
{
	public class RequestService
	{
		private readonly APIData apiData;		
		private readonly AzureUtils azureUtils;
		readonly Objects.Settings _settings;
		private const int MaxRetryAttempts = 3;
		private const int DelayMillisecondsBase = 1000;

		public RequestService(Objects.Settings settings)
		{
			_settings = settings;
			apiData = new APIData(_settings.ConnectionString ?? string.Empty);
			azureUtils = new AzureUtils();
		}

		/// <summary>
		/// Crea una nueva solicitud de forma asíncrona
		/// </summary>
		public async Task<CreateRequest> CreateRequestAsync(string name, string payload)
		{			
			if (apiData.ExistsByNameAndPayload(name, payload))
				throw new InvalidOperationException("Ya existe una solicitud con el mismo Name y Payload.");
				
			var request = new CreateRequest
			{
				Id = Guid.NewGuid(),
				Name = name,
				Payload = payload,
				StatusName = "Pending",
				Message = "Procesando solicitud.",
				CreatedAt = DateTime.UtcNow
			};

			apiData.Insert(request);
				
			_ = Task.Run(async () => await ProcessAzureQueueAsync(request.Id, request.CreatedAt));

			return request;			
		}

		/// <summary>
		/// Procesa el envío a Azure Queue de forma asíncrona en background con reintentos
		/// </summary>
		private async Task ProcessAzureQueueAsync(Guid requestId, DateTime createdAt)
		{
			int attempt = 0;
			Exception? lastException = null;

			try
			{
				var queueMessage = new QueueMessage
				{
					Id = requestId,
					CreatedAt = createdAt,
					EventType = "RequestCreated"
				};

				string messageJson = JsonSerializer.Serialize(queueMessage);

				// Intentar enviar con reintentos
				for (attempt = 1; attempt <= MaxRetryAttempts; attempt++)
				{
					try
					{
						await Task.Run(() => azureUtils.UploadMesage(_settings.AzureConnectionString, _settings.AzureQueueName, messageJson));
						
						apiData.UpdateStatus(requestId, "Processed", $"Mensaje enviado a la cola exitosamente (intento {attempt}).");
						return; 
					}
					catch (Exception ex)
					{
						lastException = ex;
						if (attempt < MaxRetryAttempts)
						{
							// Calcular delay con backoff exponencial: 1s, 2s, 4s
							int delayMs = DelayMillisecondsBase * (int)Math.Pow(2, attempt - 1);
							await Task.Delay(delayMs);
						}
					}
				}
				apiData.UpdateStatus(requestId, "Failed", 
					$"Error al enviar mensaje a la cola después de {MaxRetryAttempts} intentos: {lastException?.Message}");
					
			}
			catch (Exception ex)
			{
				apiData.UpdateStatus(requestId, "Failed", $"Error inesperado: {ex.Message}");
			}
		}

		/// <summary>
		/// Obtiene una solicitud por su ID
		/// </summary>
		public CreateRequest? GetRequestById(Guid id)
		{
			return apiData.GetById(id);		
		}

		/// <summary>
		/// Obtiene todas las solicitudes
		/// </summary>
		public List<CreateRequest> GetAllRequests()
		{			
		    return apiData.GetAll();			
		}

		/// <summary>
		/// Actualiza el estado de una solicitud
		/// </summary>
		public void UpdateRequestStatus(Guid id, string statusName, string? message = null)
		{
			apiData.UpdateStatus(id, statusName, message);
		}
	}
}
