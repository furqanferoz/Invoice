using System;

namespace Invoice.Domain.Entities
{
    public class DeliveryChallan : BaseEntity
    {
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;
        public DateTime ChallanDate { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = "Draft";
    }
}
