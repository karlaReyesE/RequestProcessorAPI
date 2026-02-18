using Microsoft.WindowsAzure.Storage;
using Microsoft.WindowsAzure.Storage.Queue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RequestProcessor.Business.Utils
{
    public class AzureUtils
    {
		public void UploadMesage(string connectionString, string queueName, string messageString)
		{
			try
			{
				CloudStorageAccount storageAccount = CloudStorageAccount.Parse(connectionString);

				CloudQueueClient queueClient = storageAccount.CreateCloudQueueClient();

				CloudQueue queue = queueClient.GetQueueReference(queueName);
				queue.CreateIfNotExistsAsync().Wait();

				// Create a message and add it to the queue
				CloudQueueMessage message = new CloudQueueMessage(messageString);
				queue.AddMessageAsync(message);
			}
			catch { throw; }
		}
	}
}
