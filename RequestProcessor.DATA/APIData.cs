using RequestProcessor.OBJ;
using System.Data;
using Microsoft.Extensions.Logging;

namespace RequestProcessor.DATA
{
	public class APIData
	{
		private readonly string connectionString;

		public APIData(string connectionString)
		{
			this.connectionString = connectionString;
		}

		/// <summary>
		/// Inserta una nueva solicitud
		/// </summary>
		public int Insert(CreateRequest request)
		{
			try
			{				
				var db = new SQLDatabase(connectionString)
				{
					CommandText = "SP_InsertRequest",
					Parameters = new Dictionary<string, object>
					{
						{ "@Id", request.Id },
						{ "@Name", request.Name },
						{ "@Payload", request.Payload },
						{ "@Message", request.Message ?? string.Empty },
						{ "@CreatedAt", request.CreatedAt }
					}
				};

				int result = db.ExecuteNonQuery();
				return result;
			}
			catch 
			{
				throw;
			}
		}

		/// <summary>
		/// Verifica si existe una solicitud con el mismo Name y Payload
		/// </summary>
		public bool ExistsByNameAndPayload(string name, string payload)
		{
			try
			{
				var db = new SQLDatabase(connectionString)
				{
					CommandText = "SP_CheckRequestExists",
					Parameters = new Dictionary<string, object>
					{
						{ "@Name", name },
						{ "@Payload", payload }
					}
				};

				object result = db.ExecuteScalar();
				bool exists = Convert.ToInt32(result) > 0;

				return exists;
			}
			catch
			{
				throw;
			}
		}

		/// <summary>
		/// Obtiene una solicitud por su ID
		/// </summary>
		public CreateRequest? GetById(Guid id)
		{
			try
			{
				var db = new SQLDatabase(connectionString)
				{
					CommandText = "SP_GetRequestById",
					Parameters = new Dictionary<string, object>
					{
						{ "@Id", id }
					}
				};

				DataTable dt = db.ExecuteDataTableCommand();

				if (dt.Rows.Count > 0)
				{
					DataRow row = dt.Rows[0];
					return new CreateRequest
					{
						Id = Guid.Parse(row["Id"].ToString()!),
						Name = row["Name"].ToString()!,
						Payload = row["Payload"].ToString()!,
						StatusName =  row["StatusName"].ToString()!,
						Message = row["Message"].ToString(),
						CreatedAt = Convert.ToDateTime(row["CreatedAt"])
					};
				}

				return null;
			}
			catch
			{
				throw;
			}
		}

	/// <summary>
	/// Obtiene todas las solicitudes
	/// </summary>
	public List<CreateRequest> GetAll()
	{
		try
		{
			var db = new SQLDatabase(connectionString)
			{
				CommandText = "SP_GetAllRequests",
				Parameters = new Dictionary<string, object>()
			};

			DataTable dt = db.ExecuteDataTableCommand();
			List<CreateRequest> requests = new List<CreateRequest>();

			foreach (DataRow row in dt.Rows)
			{
				requests.Add(new CreateRequest
				{
					Id = Guid.Parse(row["Id"].ToString()!),
					Name = row["Name"].ToString()!,
					Payload = row["Payload"].ToString()!,
					StatusName = row["StatusName"].ToString()!,
					Message = row["Message"].ToString(),
					CreatedAt = Convert.ToDateTime(row["CreatedAt"])
				});
			}

			return requests;
		}
			catch
			{
				throw;
			}
		}

	/// <summary>
	/// Actualiza el estado de una solicitud
	/// </summary>
	public int UpdateStatus(Guid id, string statusName, string? message = null)
	{
		try
		{
			var db = new SQLDatabase(connectionString)
			{
				CommandText = "SP_UpdateRequestStatus",
				Parameters = new Dictionary<string, object>
				{
					{ "@Id", id },
					{ "@StatusName", statusName },
					{ "@Message", message ?? string.Empty }
				}
			};

			int result = db.ExecuteNonQuery();
			return result;
		}
			catch
			{
				throw;
			}
		}

}
}
