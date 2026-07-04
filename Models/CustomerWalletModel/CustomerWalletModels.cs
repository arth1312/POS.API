using System;
using System.Collections.Generic;

namespace POS.Models
{
    public class ProcessWalletTransactionRequest
    {
        public Guid PublicId { get; set; }
        public string TransactionType { get; set; } // 'Credit' or 'Debit'
        public decimal Amount { get; set; }
        public string Source { get; set; }
        public int? ReferenceId { get; set; }
        public string? Notes { get; set; }
        public string CreatedBy { get; set; }
    }

    public class CustomerWalletBalanceResponse
    {
        public int WalletId { get; set; }
        public Guid PublicId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public decimal Balance { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class WalletTransactionResponse
    {
        public int TransactionId { get; set; }
        public Guid PublicId { get; set; }
        public string TransactionType { get; set; }
        public decimal Amount { get; set; }
        public string Source { get; set; }
        public int? ReferenceId { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }
        public int TotalCount { get; set; }
    }

    public class WalletBalanceDataResponse
    {
        public CustomerWalletBalanceResponse BalanceInfo { get; set; }
        public List<WalletTransactionResponse> Transactions { get; set; }
        public int TotalCount { get; set; }
    }

    public class DeleteWalletTransactionRequest
    {
        public Guid PublicId { get; set; }
        public string UpdatedBy { get; set; }
    }

    public class ExportResult
    {
        public byte[] FileContents { get; set; }
        public string ContentType { get; set; }
        public string FileName { get; set; }
    }
}
