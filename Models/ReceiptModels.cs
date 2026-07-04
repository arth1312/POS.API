using System;
using System.Collections.Generic;

namespace POS.Models
{
    public class ReceiptHeader
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; }
        public string TableNumber { get; set; }
        public decimal SubTotal { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TipAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ReceiptItem
    {
        public string ItemName { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class ReceiptPayment
    {
        public string PaymentMethodName { get; set; }
        public decimal AmountReceived { get; set; }
        public decimal ChangeReturned { get; set; }
    }

    public class ReceiptResponse
    {
        public ReceiptHeader Header { get; set; }
        public List<ReceiptItem> Items { get; set; }
        public ReceiptPayment Payment { get; set; }
    }
}
