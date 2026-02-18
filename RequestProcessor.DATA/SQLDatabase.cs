using System.Data;
using Microsoft.Data.SqlClient;

namespace RequestProcessor.DATA
{
	public class SQLDatabase
	{
		public string CommandText { get; set; }
		public Dictionary<string, object> Parameters { get; set; }
		private SqlConnection sqlConnection;
		readonly string connectionString;

		public SQLDatabase(string connectionString)
		{
			this.connectionString = connectionString;
		}

		SqlConnection StartConnection()
		{
			sqlConnection = new SqlConnection(connectionString);
			try
			{
				if (sqlConnection.State == System.Data.ConnectionState.Closed)
					sqlConnection.Open();

			}
			catch (Exception)
			{
				throw;
			}

			return sqlConnection;
		}

		void CloseConnection()
		{
			if (sqlConnection.State == System.Data.ConnectionState.Open)
			{
				sqlConnection.Close();
				sqlConnection.Dispose();
			}
			else
				sqlConnection.Dispose();
		}

		void AddParameters(SqlCommand sqlCommand)
		{
			if (Parameters != null)
				foreach (KeyValuePair<string, object> item in Parameters)
					sqlCommand.Parameters.AddWithValue(item.Key, item.Value);
		}

		public int ExecuteNonQuery(CommandType commandType = CommandType.StoredProcedure)
		{
			int value = -1;
			try
			{
				using (SqlCommand sqlCommand = new SqlCommand(CommandText, StartConnection()))
				{
					AddParameters(sqlCommand);
					sqlCommand.CommandType = commandType;
					value = sqlCommand.ExecuteNonQuery();
				}
			}
			catch (Exception) { throw; }
			finally { CloseConnection(); }
			return value;
		}

		public object ExecuteScalar(CommandType commandType = CommandType.StoredProcedure)
		{
			object value;
			try
			{
				using (SqlCommand sqlCommand = new SqlCommand(CommandText, StartConnection()))
				{
					AddParameters(sqlCommand);
					sqlCommand.CommandType = commandType;
					value = sqlCommand.ExecuteScalar();
				}
			}
			catch (Exception) { throw; }
			finally { CloseConnection(); }
			return value;
		}

		public DataTable ExecuteDataTableCommand(CommandType commandType = CommandType.StoredProcedure)
		{
			DataTable dt;
			try
			{
				using (SqlCommand sqlCommand = new SqlCommand(CommandText, StartConnection()))
				{
					AddParameters(sqlCommand);
					sqlCommand.CommandType = commandType;
					using (SqlDataAdapter da = new SqlDataAdapter(sqlCommand))
					using (dt = new DataTable())
						da.Fill(dt);
				}
			}
			catch (Exception) { throw; }
			finally { CloseConnection(); }
			return dt;
		}

		public DataSet ExecuteDataSetCommand(CommandType commandType = CommandType.StoredProcedure)
		{
			DataSet ds;
			try
			{
				using (SqlCommand sqlCommand = new SqlCommand(CommandText, StartConnection()))
				{
					AddParameters(sqlCommand);
					sqlCommand.CommandType = commandType;
					using (SqlDataAdapter da = new SqlDataAdapter(sqlCommand))
					using (ds = new DataSet())
						da.Fill(ds);
				}
			}
			catch (Exception) { throw; }
			finally { CloseConnection(); }
			return ds;
		}
	}

}
