using System;
using System.Collections.Generic;

using System.ComponentModel.DataAnnotations.Schema;

namespace InvoiceQuestPdfRepositoryPattern.Models
	{
		public class Invoice
		{
			public int Id { get; set; }

			// Invoice info
			public string InvoiceNumber { get; set; } = string.Empty;
			public DateTime InvoiceDate { get; set; }
			public DateTime DueDate { get; set; }

			// From (Seller)
			public string FromName { get; set; } = string.Empty;
			public string FromAddress { get; set; } = string.Empty;
			public string FromEmail { get; set; } = string.Empty;
			public string FromPhone { get; set; } = string.Empty;

			// To (Customer)
			public string ToName { get; set; } = string.Empty;
			public string ToAddress { get; set; } = string.Empty;
			public string ToEmail { get; set; } = string.Empty;
			public string ToPhone { get; set; } = string.Empty;

			// Items
			public List<InvoiceItem> Items { get; set; } = new();

			// Calculated total
			public decimal TotalAmount { get; set; }

			// Comments
			public string? Comments { get; set; }
		}
	}


