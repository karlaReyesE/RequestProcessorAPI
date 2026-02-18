using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RequestProcessor.Objects
{
	public class Settings
	{
		public string ConnectionString { get; set; }
		public string AzureConnectionString { get; set; }
		public string AzureQueueName { get; set; }
	}
}
