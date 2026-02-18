using Microsoft.AspNetCore.Mvc;
using RequestProcessor.Business;
using RequestProcessor.OBJ;
using RequestProcessor.DATA;

namespace RequestProcessor.Controllers
{
	[ApiController]
	[Route("api/v1/[controller]")]
	public class RequestsController : ControllerBase
	{
		private readonly ILogger<RequestsController> _logger;
		private readonly RequestService _requestService;

		public RequestsController(ILogger<RequestsController> logger, RequestService requestService)
	    {
			_logger = logger;
			_requestService = requestService;
		}

		/// <summary>
		/// Crear una nueva petición
		/// </summary>
		/// <param name="Request">Datos de la petición (Name y Payload)</param>
		/// <returns>La petición creada</returns>
		[HttpPost]
		[ProducesResponseType(typeof(CreateRequest), StatusCodes.Status201Created)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status409Conflict)]
		[ProducesResponseType(StatusCodes.Status500InternalServerError)]
		public async Task<IActionResult> CreateRequest([FromBody] Request dto)
		{
			_logger.LogInformation("[CONTROLLER] POST /api/requests - Recibida solicitud de creación");
			_logger.LogInformation("[CONTROLLER] Name={Name}, PayloadLength={Length}", dto.Name, dto.Payload?.Length ?? 0);

			try
			{
				if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.Payload))
				{
					_logger.LogWarning("[CONTROLLER] Validación fallida: Name o Payload vacíos");
					return BadRequest(new { message = "Name y Payload son requeridos." });
				}

				CreateRequest request = await _requestService.CreateRequestAsync(dto.Name, dto.Payload);
				_logger.LogInformation("[CONTROLLER] Petición creada exitosamente (estado Pending): {RequestId}", request.Id);

				return CreatedAtAction(nameof(GetRequestById), new { id = request.Id }, request);
			}
			catch (InvalidOperationException ex)
			{
				_logger.LogWarning(ex, "[CONTROLLER] Petición duplicada rechazada: Name={Name}", dto.Name);
				return Conflict(new { message = ex.Message });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "[CONTROLLER] Error al crear la petición");
				return StatusCode(500, new { message = "Error interno al crear la petición", error = ex.Message });
			}
		}

		/// <summary>
		/// Consultar petición por ID
		/// </summary>
		/// <param name="id">GUID de la petición</param>
		/// <returns>La petición encontrada</returns>
		[HttpGet("{id:guid}")]
		[ProducesResponseType(typeof(CreateRequest), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		[ProducesResponseType(StatusCodes.Status500InternalServerError)]
		public IActionResult GetRequestById(Guid id)
		{
			_logger.LogInformation("[CONTROLLER] GET /api/requests/{RequestId}", id);

			try
			{
				CreateRequest? request = _requestService.GetRequestById(id);

				if (request == null)
				{
					_logger.LogWarning("[CONTROLLER] Request no encontrado: {RequestId}", id);
					return NotFound(new { message = $"Petición con ID {id} no encontrada." });
				}

				_logger.LogInformation("[CONTROLLER] ? Request devuelto: {RequestId}", id);
				return Ok(request);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "[CONTROLLER] Error al consultar la petición {RequestId}", id);
				return StatusCode(500, new { message = "Error interno al consultar la petición", error = ex.Message });
			}
		}

		/// <summary>
		/// Consultar todas las peticiones
		/// </summary>
		/// <returns>Lista de todas las peticiones</returns>
		[HttpGet]
		[ProducesResponseType(typeof(List<CreateRequest>), StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status500InternalServerError)]
		public IActionResult GetAllRequests()
		{
			_logger.LogInformation("[CONTROLLER] GET /api/requests - Consultando todos");

			try
			{
				List<CreateRequest> requests = _requestService.GetAllRequests();
				_logger.LogInformation("[CONTROLLER] ? Total de Requests devueltos: {Count}", requests.Count);
				return Ok(requests);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "[CONTROLLER] Error al consultar todas las peticiones");
				return StatusCode(500, new { message = "Error interno al consultar las peticiones", error = ex.Message });
			}
		}

	}
}
