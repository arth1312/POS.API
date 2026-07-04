namespace POS.Models
{
    // ==========================================
    // Report Models: Sales
    // ==========================================

    public class SalesDailySalesResponse
    {
        public DateTime? SalesDate { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalSales { get; set; }
    }

    public class SalesMonthlySalesResponse
    {
        public int YearNo { get; set; }
        public int MonthNo { get; set; }
        public string? MonthName { get; set; }
        public decimal MonthlySales { get; set; }
    }

    public class SalesYearlySalesResponse
    {
        public int YearNo { get; set; }
        public decimal YearlySales { get; set; }
    }

    public class SalesTaxDiscountResponse
    {
        public decimal TotalTax { get; set; }
        public decimal TotalDiscount { get; set; }
    }

    public class SalesPaymentMethodResponse
    {
        public string? PaymentMethodName { get; set; }
        public int TotalTransactions { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class SalesCancelledOrdersResponse
    {
        public int CancelledOrders { get; set; }
        public decimal CancelledAmount { get; set; }
    }

    public class SalesProfitMarginResponse
    {
        public decimal Revenue { get; set; }
        public decimal Tax { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal Profit { get; set; }
        public decimal ProfitMarginPercentage { get; set; }
    }

    public class SalesReportResponse
    {
        public List<SalesDailySalesResponse>? DailySales { get; set; }
        public List<SalesMonthlySalesResponse>? MonthlySales { get; set; }
        public List<SalesYearlySalesResponse>? YearlySales { get; set; }
        public SalesTaxDiscountResponse? TaxDiscountSummary { get; set; }
        public List<SalesPaymentMethodResponse>? PaymentMethodSummary { get; set; }
        public SalesCancelledOrdersResponse? CancelledOrders { get; set; }
        public SalesProfitMarginResponse? ProfitMargin { get; set; }
    }
}
