using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace InvoiceQuestPdfRepositoryPattern.Models
{
	public class InvoiceItem
	{
		public int Id { get; set; }

		public int InvoiceId { get; set; }

		[JsonIgnore]
		public Invoice? Invoice { get; set; }   // ✅ make nullable

		public string ProductName { get; set; } = string.Empty;

		public int Quantity { get; set; }

		[Column(TypeName = "decimal(18,2)")]
		public decimal Price { get; set; }

		[NotMapped]                               // ✅ not stored in DB
		public decimal Total => Quantity * Price;
	}
}
