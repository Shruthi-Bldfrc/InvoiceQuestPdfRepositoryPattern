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
							.Background(Colors.Grey.Lighten2)
							.Padding(15)
							.Row(row =>
							{
								row.RelativeItem().Column(col =>
								{
									col.Item().Text($"Invoice #{invoice.InvoiceNumber}")
										.FontSize(20)
										.Bold()
										.FontColor(Colors.Blue.Darken3);

									col.Item().Text($"Issue date: {invoice.InvoiceDate:dd.MM.yyyy}");
									col.Item().Text($"Due date: {invoice.DueDate:dd.MM.yyyy}");
								});

								row.ConstantItem(140)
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
						//========== From ============
								column.Item().Row(row =>
								{
									row.RelativeItem().Background(Colors.White).Padding(12).Column(col =>
									{
										col.Item().Text("FROM")
											.SemiBold()
											.FontSize(11)
											.FontColor(Colors.Blue.Darken2);

										col.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten2);

										col.Item().PaddingTop(5).Text(invoice.FromName).Bold();
										col.Item().Text(invoice.FromAddress);
										col.Item().Text(invoice.FromEmail);
										col.Item().Text(invoice.FromPhone);
									});

									row.ConstantItem(30); //between gap both from and  billto
							// === Bill To ===
									row.RelativeItem().Background(Colors.White).Padding(12).Column(col =>
									{
										col.Item().Text("BILL TO")
											.SemiBold()
											.FontSize(11)
											.FontColor(Colors.Blue.Darken2);

										col.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten2);

										col.Item().PaddingTop(5).Text(invoice.ToName).Bold();
										col.Item().Text(invoice.ToAddress);
										col.Item().Text(invoice.ToEmail);
										col.Item().Text(invoice.ToPhone);
									});
								});
								column.Item().PaddingVertical(20);
								//=====Table====
								column.Item().Table(table =>
								{
									table.ColumnsDefinition(columns =>
									{
										columns.ConstantColumn(30); //#
										columns.RelativeColumn(); //product
										columns.ConstantColumn(90); //unit price
										columns.ConstantColumn(70);//quantity
										columns.ConstantColumn(110); //total

									});
									//=========Table Header Style===========
									IContainer HeaderCellStyle(IContainer container)
									{
										return container
											.Background(Colors.Blue.Darken2)
											.PaddingVertical(4) // reduced height
											.PaddingHorizontal(6)
											.AlignMiddle()
											.DefaultTextStyle(x =>
												x.FontColor(Colors.White)
												 .FontSize(10)
												 .SemiBold());
									}
									table.Header(header =>
									{
										header.Cell().Element(HeaderCellStyle).AlignCenter().Text("#");
										header.Cell().Element(HeaderCellStyle).Text("Product");
										header.Cell().Element(HeaderCellStyle).AlignRight().Text("Unit Price");
										header.Cell().Element(HeaderCellStyle).AlignRight().Text("Quantity");
										header.Cell().Element(HeaderCellStyle).AlignRight().Text("Total");
									});
									int index = 1;
									int rowIndex = 0;

									if (invoice.Items != null)
									{
										foreach (var item in invoice.Items)
										{
											rowIndex++;

											var background = rowIndex % 2 == 0
												? Colors.Blue.Lighten5
												: Colors.White;

											table.Cell().Background(background).Padding(5)
												.Text(index++.ToString());

											table.Cell().Background(background).Padding(5)
												.Text(item.ProductName);

											table.Cell().Background(background).Padding(5)
												.AlignRight()
												.Text($"{item.Price:0.00} $");

											table.Cell().Background(background).Padding(5)
												.AlignRight()
												.Text(item.Quantity.ToString());

											table.Cell().Background(background).Padding(5)
												.AlignRight()
												.Text($"{item.Price * item.Quantity:0.00} $");
										}
									}
								});
								column.Item().PaddingTop(15);
								//==========grand total===========
								column.Item()
									.AlignRight()
									.Width(220)
									.Background(Colors.Blue.Lighten5)
									.Padding(8)
									.Border(1)
									.BorderColor(Colors.Blue.Lighten3)
									.Row(row =>
									{
										row.RelativeItem().Text("Grand Total")
											.SemiBold()
											.FontSize(11);

										row.ConstantItem(90).AlignRight().Text($"{invoice.TotalAmount:0.00} $")
											.Bold()
											.FontSize(12)
											.FontColor(Colors.Blue.Darken3);
									});
								//========website link==========
								column.Item().PaddingTop(5);
								column.Item().AlignRight().Text(text =>
								{
									text.Span("Click ");
									text.Hyperlink("Here", "https://buildforcelink.com/").Underline().FontColor(Colors.Blue.Darken2);
									text.Span("To Get More About Company");
								});
								column.Item().PaddingVertical(15);
								//========comments=============
								if (!string.IsNullOrWhiteSpace(invoice.Comments))
								{
									column.Item()
										.Background(Colors.Grey.Lighten4)
										.Padding(10)
										.Column(col =>
										{
											col.Item().Text("Comments").Bold().FontColor(Colors.Blue.Darken2);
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
