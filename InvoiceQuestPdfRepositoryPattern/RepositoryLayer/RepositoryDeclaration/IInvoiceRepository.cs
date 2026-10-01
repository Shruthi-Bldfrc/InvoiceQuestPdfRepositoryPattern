using InvoiceQuestPdfRepositoryPattern.Models;

namespace InvoiceQuestPdfRepositoryPattern.RepositoryLayer.RepositoryDeclaration
{
    public interface IInvoiceRepository
    {
		Task<byte[]> GenerateInvoicePdf();
		Task<byte[]> GenerateInvoicePdfAsync(int invoiceId);
		Task<byte[]> CreateInvoicePdfAsync(List<Invoice> invoices);

		Task<byte[]> UpdateInvoicePdfAsync(int invoiceId, List<Invoice> invoices);
		Task<byte[]> DeleteInvoicePdfAsync(int invoiceId);

	}
}
