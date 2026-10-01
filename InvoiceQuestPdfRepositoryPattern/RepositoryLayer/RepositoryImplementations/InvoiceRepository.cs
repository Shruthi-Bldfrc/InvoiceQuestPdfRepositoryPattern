using InvoiceQuestPdfRepositoryPattern.Data;
using InvoiceQuestPdfRepositoryPattern.Models;
using InvoiceQuestPdfRepositoryPattern.Models.Azure_Blob;
using InvoiceQuestPdfRepositoryPattern.Models.pdf;
using InvoiceQuestPdfRepositoryPattern.RepositoryLayer.RepositoryDeclaration;
using Microsoft.EntityFrameworkCore;

namespace InvoiceQuestPdfRepositoryPattern.RepositoryLayer.RepositoryImplementations
{

	public class InvoiceRepository : IInvoiceRepository
	{
		private readonly AppDbContext _appDbcontext;

		public InvoiceRepository(AppDbContext appDbcontext)
		{
			_appDbcontext = appDbcontext;
		}

		// ================= GET ALL =================
		public async Task<byte[]> GenerateInvoicePdf()
		{
			var invoices = await _appDbcontext.Invoices.Include(i => i.Items).ToListAsync();
			if (!invoices.Any())
				throw new Exception("No invoices found");
			return await InvoicePdfGenerator.GenerateAll(invoices);
		}

		// ================= GET BY ID =================
		public async Task<byte[]> GenerateInvoicePdfAsync(int invoiceId)
		{
			var invoice = await _appDbcontext.Invoices
				.Include(i => i.Items)
				.FirstOrDefaultAsync(i => i.Id == invoiceId);

			if (invoice == null)
				throw new Exception("Invoice not found");

			return await InvoicePdfGenerator.GenerateAll(new List<Invoice> { invoice });
		}

		// ================= CREATE =================
		public async Task<byte[]> CreateInvoicePdfAsync(List<Invoice> invoices)
		{
			foreach (var invoice in invoices)
			{
				var lastId = await _appDbcontext.Invoices
					.OrderByDescending(i => i.Id)
					.Select(i => i.Id)
					.FirstOrDefaultAsync();

				invoice.InvoiceNumber = $"INV-{DateTime.Now.Year}-{(lastId + 1):0000}";

				if (invoice.Items != null && invoice.Items.Any())
					invoice.TotalAmount = invoice.Items.Sum(i => i.Price * i.Quantity);

				_appDbcontext.Invoices.Add(invoice);
			}

			await _appDbcontext.SaveChangesAsync();

			return await InvoicePdfGenerator.GenerateAll(invoices);

			/*	// Generate Invoice Number
				var lastId = await _appDbcontext.Invoices
					.OrderByDescending(i => i.Id)
					.Select(i => i.Id)
					.FirstOrDefaultAsync();

				invoice.InvoiceNumber = $"INV-{DateTime.Now.Year}-{(lastId + 1):0000}";

				// Calculate Total
				if (invoice.Items != null && invoice.Items.Any())
					invoice.TotalAmount = invoice.Items.Sum(i => i.Price * i.Quantity);

				_appDbcontext.Invoices.Add(invoice);
				await _appDbcontext.SaveChangesAsync();

				return await InvoicePdfGenerator.GenerateAll(new List<Invoice> { invoice });*/
		}


		// ================= UPDATE =================
		/*public async Task<byte[]> UpdateInvoicePdfAsync(int invoiceId, Invoice invoice)
		{
			var existing = await _appDbcontext.Invoices
				.Include(i => i.Items)
				.FirstOrDefaultAsync(i => i.Id == invoice.Id);

			if (existing == null)
				throw new Exception("Invoice not found in database");

			// Invoice info
			existing.InvoiceDate = invoice.InvoiceDate;
			existing.DueDate = invoice.DueDate;

			// From
			existing.FromName = invoice.FromName;
			existing.FromAddress = invoice.FromAddress;
			existing.FromEmail = invoice.FromEmail;
			existing.FromPhone = invoice.FromPhone;

			// To
			existing.ToName = invoice.ToName;
			existing.ToAddress = invoice.ToAddress;
			existing.ToEmail = invoice.ToEmail;
			existing.ToPhone = invoice.ToPhone;

			existing.Comments = invoice.Comments;

			// Replace items
			_appDbcontext.InvoiceItems.RemoveRange(existing.Items);

			existing.Items = invoice.Items.Select(x => new InvoiceItem
			{
				ProductName = x.ProductName,
				Quantity = x.Quantity,
				Price = x.Price
			}).ToList();

			existing.TotalAmount = existing.Items.Sum(i => i.Price * i.Quantity);

			await _appDbcontext.SaveChangesAsync();

			return await InvoicePdfGenerator.GenerateAll(new List<Invoice> { existing });
		}*/

		public async Task<byte[]> UpdateInvoicePdfAsync(int invoiceId, List<Invoice> invoices)
		{
			if (invoices == null || !invoices.Any())
				throw new ArgumentException("No invoice data provided");

			var updatedInvoice = invoices.First(); // take first invoice from list

			var existing = await _appDbcontext.Invoices
				.Include(i => i.Items)
				.FirstOrDefaultAsync(i => i.Id == invoiceId);

			if (existing == null)
				throw new Exception("Invoice not found in database");

			// Invoice info
			existing.InvoiceDate = updatedInvoice.InvoiceDate;
			existing.DueDate = updatedInvoice.DueDate;

			// From
			existing.FromName = updatedInvoice.FromName;
			existing.FromAddress = updatedInvoice.FromAddress;
			existing.FromEmail = updatedInvoice.FromEmail;
			existing.FromPhone = updatedInvoice.FromPhone;

			// To
			existing.ToName = updatedInvoice.ToName;
			existing.ToAddress = updatedInvoice.ToAddress;
			existing.ToEmail = updatedInvoice.ToEmail;
			existing.ToPhone = updatedInvoice.ToPhone;

			existing.Comments = updatedInvoice.Comments;

			// Replace items
			_appDbcontext.InvoiceItems.RemoveRange(existing.Items);

			existing.Items = updatedInvoice.Items?.Select(x => new InvoiceItem
			{
				ProductName = x.ProductName,
				Quantity = x.Quantity,
				Price = x.Price
			}).ToList() ?? new List<InvoiceItem>();

			// Recalculate total
			existing.TotalAmount = existing.Items.Sum(i => i.Price * i.Quantity);

			await _appDbcontext.SaveChangesAsync();

			return await InvoicePdfGenerator.GenerateAll(new List<Invoice> { existing });
		}


		// ================= DELETE =================
		public async Task<byte[]> DeleteInvoicePdfAsync(int invoiceId)
		{
			var invoice = await _appDbcontext.Invoices
				.Include(i => i.Items)
				.FirstOrDefaultAsync(i => i.Id == invoiceId);

			if (invoice == null)
				throw new Exception("Invoice not found");

			_appDbcontext.Invoices.Remove(invoice);
			await _appDbcontext.SaveChangesAsync();

			return await InvoicePdfGenerator.GenerateAll(new List<Invoice> { invoice });
		}
	}
}
