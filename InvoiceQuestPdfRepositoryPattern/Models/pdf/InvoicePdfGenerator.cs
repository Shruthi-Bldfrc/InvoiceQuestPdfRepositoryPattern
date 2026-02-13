using Azure.Storage.Blobs;
using InvoiceQuestPdfRepositoryPattern.Models.Azure_Blob;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.IO;

namespace InvoiceQuestPdfRepositoryPattern.Models.pdf
{
	public class InvoicePdfGenerator
	{
		public static async Task<byte[]> GenerateAll(List<Invoice> invoices)
		{
			QuestPDF.Settings.License = LicenseType.Community;

			// ✅ Load image as byte[]
			var logoPath = Path.Combine(
				AppContext.BaseDirectory,
				"Models",
				"Assets",
				"buildforce image.png"
			);
			byte[]? logoBytes = null;

			if (File.Exists(logoPath))
				logoBytes = File.ReadAllBytes(logoPath);

			var document = Document.Create(container =>
			{
				foreach (var invoice in invoices)
				{
					container.Page(page =>
					{
						page.Size(PageSizes.A4);
						page.Margin(30);
						page.DefaultTextStyle(x => x.FontSize(11));

						// ================= HEADER =================
						page.Header()
							.Height(100)
							.Background(Colors.Grey.Lighten1)
							.Padding(10)
							.Row(row =>
							{
								row.RelativeItem().Column(col =>
								{
									col.Item().Text($"Invoice #{invoice.InvoiceNumber}")
										.FontSize(18)
										.Bold();

									col.Item().Text($"Issue date: {invoice.InvoiceDate:dd.MM.yyyy}");
									col.Item().Text($"Due date: {invoice.DueDate:dd.MM.yyyy}");
								});

								row.ConstantItem(150)
									.Height(60)
									.AlignMiddle()
									.AlignRight()
									.Element(e =>
									{
										if (logoBytes != null)
											e.Image(logoBytes, ImageScaling.FitArea);
										else
											e.Text("BUILDFORCE").Bold();
									});
							});

						// ================= CONTENT =================
						page.Content()
							.Background(Colors.Grey.Lighten3)
							.Padding(20)
							.Column(column =>
							{
								column.Item().PaddingVertical(10);

								column.Item().Row(row =>
								{
									row.RelativeItem().Column(col =>
									{
										col.Item().Text("From").Bold();
										col.Item().LineHorizontal(1);
										col.Item().Text(invoice.FromName);
										col.Item().Text(invoice.FromAddress);
										col.Item().Text(invoice.FromEmail);
										col.Item().Text(invoice.FromPhone);
									});

									row.RelativeItem().Column(col =>
									{
										col.Item().Text("For").Bold();
										col.Item().LineHorizontal(1);
										col.Item().Text(invoice.ToName);
										col.Item().Text(invoice.ToAddress);
										col.Item().Text(invoice.ToEmail);
										col.Item().Text(invoice.ToPhone);
									});
								});

								column.Item().PaddingVertical(15);

								column.Item().Table(table =>
								{
									table.ColumnsDefinition(columns =>
									{
										columns.ConstantColumn(30);
										columns.RelativeColumn();
										columns.ConstantColumn(80);
										columns.ConstantColumn(60);
										columns.ConstantColumn(80);
									});

									table.Header(header =>
									{
										header.Cell().Text("#").Bold();
										header.Cell().Text("Product").Bold();
										header.Cell().Text("Unit price").Bold();
										header.Cell().Text("Quantity").Bold();
										header.Cell().Text("Total").Bold();
									});

									int index = 1;

									if (invoice.Items != null)
									{
										foreach (var item in invoice.Items)
										{
											table.Cell().Text(index++.ToString());
											table.Cell().Text(item.ProductName);
											table.Cell().Text($"{item.Price:0.00}$");
											table.Cell().Text(item.Quantity.ToString());
											table.Cell().Text($"{item.Price * item.Quantity:0.00}$");
										}
									}
								});

								column.Item().PaddingTop(10);

								column.Item().AlignRight().Text(text =>
								{
									text.Span("Grand total: ").Bold();
									text.Span($"{invoice.TotalAmount:0.00}$").Bold();
								});

								column.Item().PaddingVertical(15);

								if (!string.IsNullOrWhiteSpace(invoice.Comments))
								{
									column.Item()
										.Background(Colors.Grey.Lighten2)
										.Padding(10)
										.Column(col =>
										{
											col.Item().Text("Comments").Bold();
											col.Item().Text(invoice.Comments);
										});
								}
							});

						// ================= FOOTER =================
						page.Footer()
							.Height(50)
							.Background(Colors.Grey.Lighten1)
							.AlignCenter()
							.AlignMiddle()
							.Text(x =>
							{
								x.Span("Page ");
								x.CurrentPageNumber();
							});
					});
				}
			});

			return document.GeneratePdf();
		}
	}
}
