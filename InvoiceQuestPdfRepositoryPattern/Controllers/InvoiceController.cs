using InvoiceQuestPdfRepositoryPattern.Models;
using InvoiceQuestPdfRepositoryPattern.ServiceLayer.ServiceDeclaration;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.Xml;

namespace InvoiceQuestPdfRepositoryPattern.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceController : ControllerBase
    {
		private readonly IInvoiceService _invoiceservice;

		public InvoiceController(IInvoiceService invoiceservice)
		{
			_invoiceservice = invoiceservice;
		}
		[HttpGet("download-latest")]
		public async Task<IActionResult> DownloadLatestInvoice()
		{
			var pdfBytes = await _invoiceservice.DownloadInvoice();

			return File(pdfBytes, "application/pdf", "LatestInvoice.pdf");
		}

		[HttpGet("download/{id}")]
		public async Task<IActionResult> DownloadInvoice(int id)
		{
			var pdfBytes = await _invoiceservice.DownloadInvoiceAsync(id);

			return File(pdfBytes, "application/pdf", $"Invoice_{id}.pdf");
		}
		[HttpPost("create")]
		public async Task<IActionResult> CreateInvoice(List<Invoice> invoices)
		{
			var pdfBytes = await _invoiceservice.CreateInvoiceAsync(invoices);
			return File(pdfBytes, "application/pdf", "CreatedInvoice.pdf");
		}
		[HttpPut("update")]
		public async Task<IActionResult> UpdateInvoice(int invoiceId, List<Invoice> invoices)
		{
			if (invoices == null || !invoices.Any())
				return BadRequest("No invoice data provided.");

			var pdf = await _invoiceservice.UpdateInvoice(invoiceId, invoices);

			return File(pdf, "application/pdf", $"UpdatedInvoice_{invoiceId}.pdf");
		}

		[HttpDelete("delete/{id}")]
		public async Task<IActionResult> DeleteInvoice(int id)
		{
			var pdf = await _invoiceservice.DeleteInvoice(id);
			return File(pdf, "application/pdf", $"DeletedInvoice_{id}.pdf");
		}
	}
}

