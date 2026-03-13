using System;
using System.Collections.Generic;

namespace Invoice.Domain.Entities
{
    public class InvoiceEntity : BaseEntity
    {
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;
        public DateTime InvoiceDate { get; set; } = DateTime.UtcNow;
        public decimal TotalAmount { get; set; }
        
        // Let's add an enum for status, or a simple string will do for now
        public string Status { get; set; } = "Draft"; 
    }
}
