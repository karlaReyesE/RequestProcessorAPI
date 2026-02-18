namespace RequestProcessor.OBJ
{
	public class QueueMessage
	{
		public Guid Id { get; set; }
		public DateTime CreatedAt { get; set; }
		public string EventType { get; set; } = "RequestCreated";
	}
}
