namespace InvoiceQuestPdfRepositoryPattern.Models.Azure_Blob
{
    public class AzureBlobSettings
    {
		public string ConnectionString { get; set; }
		public string ContainerName { get; set; }

		public string BaseUrl { get; set; }
	}
}
