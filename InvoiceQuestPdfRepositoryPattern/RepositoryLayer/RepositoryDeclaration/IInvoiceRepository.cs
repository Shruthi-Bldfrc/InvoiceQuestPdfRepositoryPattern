using InvoiceQuestPdfRepositoryPattern.Models;

namespace InvoiceQuestPdfRepositoryPattern.RepositoryLayer.RepositoryDeclaration
{
    public interface IInvoiceRepository
    {
		Task<byte[]> GenerateInvoicePdf();
		Task<byte[]> GenerateInvoicePdfAsync(int invoiceId);
		Task<byte[]> CreateInvoicePdfAsync(Invoice invoice);

		Task<byte[]> UpdateInvoicePdfAsync(int invoiceId,Invoice invoice);
		Task<byte[]> DeleteInvoicePdfAsync(int invoiceId);

	}
}
