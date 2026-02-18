namespace RequestProcessor.OBJ
{
	public class CreateRequest: Request
	{
		public Guid Id { get; set; }
		public DateTime CreatedAt { get; set; }
		public string? StatusName { get; set; }
		public string? Message { get; set; }
	}

}

