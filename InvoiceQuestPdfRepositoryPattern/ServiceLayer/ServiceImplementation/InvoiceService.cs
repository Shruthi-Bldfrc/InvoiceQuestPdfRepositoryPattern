using InvoiceQuestPdfRepositoryPattern.Models;
using InvoiceQuestPdfRepositoryPattern.RepositoryLayer.RepositoryDeclaration;
using InvoiceQuestPdfRepositoryPattern.ServiceLayer.ServiceDeclaration;

namespace InvoiceQuestPdfRepositoryPattern.ServiceLayer.ServiceImplementation
{
	public class InvoiceService : IInvoiceService
	{
		private readonly IInvoiceRepository _invoiceRepository;

		public InvoiceService(IInvoiceRepository invoiceRepository)
		{
			_invoiceRepository = invoiceRepository;
		}
		public async Task<byte[]> DownloadInvoice()
		{
			return await _invoiceRepository.GenerateInvoicePdf();
		}
		public async Task<byte[]> DownloadInvoiceAsync(int invoiceId)
		{
			return await _invoiceRepository.GenerateInvoicePdfAsync(invoiceId);
		}
		public async Task<byte[]> CreateInvoiceAsync(Invoice invoice)
		{
			return await _invoiceRepository.CreateInvoicePdfAsync(invoice);

		}
		public async Task<byte[]> UpdateInvoice(int invoiceId, Invoice invoice)
		{
			return await _invoiceRepository.UpdateInvoicePdfAsync(invoiceId,invoice);
		}

		public async Task<byte[]> DeleteInvoice(int invoiceId)
		{
			return await _invoiceRepository.DeleteInvoicePdfAsync(invoiceId);
		}
	}
}
