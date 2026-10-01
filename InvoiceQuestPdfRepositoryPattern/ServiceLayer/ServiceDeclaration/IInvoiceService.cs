using InvoiceQuestPdfRepositoryPattern.Models;

namespace InvoiceQuestPdfRepositoryPattern.ServiceLayer.ServiceDeclaration
{
    public interface IInvoiceService
    {
		 Task<byte[]> DownloadInvoice();
		 Task<byte[]> DownloadInvoiceAsync(int invoiceId);

		Task<byte[]> CreateInvoiceAsync(List<Invoice> invoices);

		Task<byte[]> UpdateInvoice(int invoiceId,List<Invoice> invoices);
		Task<byte[]> DeleteInvoice(int invoiceId);

	}
}
