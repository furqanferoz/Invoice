using System;

namespace Invoice.Domain.Entities
{
    public class Quotation : BaseEntity
    {
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;
        public DateTime QuotationDate { get; set; } = DateTime.UtcNow;
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Draft";
    }
}
