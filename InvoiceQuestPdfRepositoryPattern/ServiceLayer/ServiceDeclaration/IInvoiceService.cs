using InvoiceQuestPdfRepositoryPattern.Models;

namespace InvoiceQuestPdfRepositoryPattern.ServiceLayer.ServiceDeclaration
{
    public interface IInvoiceService
    {
		 Task<byte[]> DownloadInvoice();
		 Task<byte[]> DownloadInvoiceAsync(int invoiceId);

		Task<byte[]> CreateInvoiceAsync(Invoice invoice);

		Task<byte[]> UpdateInvoice(int invoiceId,Invoice invoice);
		Task<byte[]> DeleteInvoice(int invoiceId);

	}
}
