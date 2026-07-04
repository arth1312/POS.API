using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Threading.Tasks;
using POS.Models;
using POS.Services.Interfaces;
using POS.Helpers;
using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace POS.Services.Implementation
{
    public class WalletService : IWalletService
    {
        private readonly GeneralFunctions _gf;

        public WalletService(GeneralFunctions generalFunctions)
        {
            _gf = generalFunctions;
        }

        public async Task<ApiResponse<object>> ProcessTransactionAsync(ProcessWalletTransactionRequest request)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "PublicId", request.PublicId.ToString() },
                    { "TransactionType", request.TransactionType },
                    { "Amount", request.Amount.ToString() },
                    { "Source", request.Source },
                    { "CreatedBy", request.CreatedBy }
                };

                if (request.ReferenceId.HasValue)
                    parameters.Add("ReferenceId", request.ReferenceId.Value.ToString());

                if (!string.IsNullOrEmpty(request.Notes))
                    parameters.Add("Notes", request.Notes);

                var ds = await _gf.GetDataSetFromParamsAsync("USP_ProcessWalletTransaction", parameters);

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                {
                    return new ApiResponse<object> { Success = false, Message = "No response from database", StatusCode = 500 };
                }

                var row = ds.Tables[0].Rows[0];
                int statusCode = Convert.ToInt32(row["StatusCode"]);
                string message = row["StatusMessage"]?.ToString() ?? "";

                return ApiResponse<object>.FromSP(null, statusCode, message);
            }
            catch (Exception ex)
            {
                return new ApiResponse<object>
                {
                    Success = false,
                    Message = "Error processing wallet transaction: " + ex.Message,
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<WalletBalanceDataResponse>> GetBalanceAsync(Guid publicId, int pageNumber = 1, int pageSize = 25)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "PublicId", publicId.ToString() },
                    { "PageNumber", pageNumber.ToString() },
                    { "PageSize", pageSize.ToString() }
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_GetCustomerWalletBalance", parameters);

                if (ds == null || ds.Tables.Count == 0)
                {
                    return new ApiResponse<WalletBalanceDataResponse> { Success = false, Message = "No response from database", StatusCode = 500 };
                }

                var response = new WalletBalanceDataResponse();

                // Table 0: Balance Info
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    response.BalanceInfo = DataRowToObject.CreateItemFromRow<CustomerWalletBalanceResponse>(ds.Tables[0].Rows[0]);
                }
                else
                {
                    return new ApiResponse<WalletBalanceDataResponse> { Success = false, Message = "Customer wallet not found", StatusCode = 404 };
                }

                // Table 1: Transaction History
                if (ds.Tables.Count > 1)
                {
                    response.Transactions = DataRowToObject.CreateListFromTable<WalletTransactionResponse>(ds.Tables[1]);
                    if (response.Transactions.Count > 0)
                    {
                        response.TotalCount = response.Transactions[0].TotalCount;
                    }
                }
                else
                {
                    response.Transactions = new List<WalletTransactionResponse>();
                }

                return new ApiResponse<WalletBalanceDataResponse>
                {
                    Success = true,
                    Message = "Wallet balance retrieved successfully",
                    StatusCode = 200,
                    Data = response
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<WalletBalanceDataResponse>
                {
                    Success = false,
                    Message = "Error retrieving wallet balance: " + ex.Message,
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<object>> DeleteTransactionAsync(Guid publicId, string updatedBy)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "PublicId", publicId.ToString() },
                    { "UpdatedBy", updatedBy }
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_DeleteWalletTransaction", parameters);

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                {
                    return new ApiResponse<object> { Success = false, Message = "No response from database", StatusCode = 500 };
                }

                var row = ds.Tables[0].Rows[0];
                int statusCode = Convert.ToInt32(row["StatusCode"]);
                string message = row["StatusMessage"]?.ToString() ?? "";

                return ApiResponse<object>.FromSP(null, statusCode, message);
            }
            catch (Exception ex)
            {
                return new ApiResponse<object>
                {
                    Success = false,
                    Message = "Error deleting wallet transaction: " + ex.Message,
                    StatusCode = 500
                };
            }
        }
        public async Task<ApiResponse<ExportResult>> ExportTransactionsAsync(Guid publicId, string format, string customerName = "")
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "PublicId", publicId.ToString() }
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_ExportWalletTransactions", parameters);

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                {
                    return new ApiResponse<ExportResult> { Success = false, Message = "No transactions found to export", StatusCode = 404 };
                }

                var table = ds.Tables[0];

                if (table.Columns.Contains("StatusCode"))
                {
                    var statusCode = Convert.ToInt32(table.Rows[0]["StatusCode"]);
                    var statusMessage = table.Rows[0]["StatusMessage"].ToString();
                    return new ApiResponse<ExportResult> { Success = false, Message = statusMessage, StatusCode = statusCode };
                }

                var result = new ExportResult();
                format = format.ToLower();

                if (format == "excel")
                {
                    using var wb = new ClosedXML.Excel.XLWorkbook();
                    var ws = wb.Worksheets.Add(table, "Transactions");
                    ws.Columns().AdjustToContents();
                    
                    using var ms = new System.IO.MemoryStream();
                    wb.SaveAs(ms);
                    result.FileContents = ms.ToArray();
                    result.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    result.FileName = $"Wallet_Transactions_{publicId}.xlsx";
                }
                else if (format == "pdf")
                {
                    QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
                    
                    var document = QuestPDF.Fluent.Document.Create(container =>
                    {
                        container.Page(page =>
                        {
                            page.Size(QuestPDF.Helpers.PageSizes.A4);
                            page.Margin(1, QuestPDF.Infrastructure.Unit.Centimetre);
                            page.PageColor(QuestPDF.Helpers.Colors.White);
                            page.DefaultTextStyle(x => x.FontSize(10));

                            page.Header().Element(ComposeHeader);

                            void ComposeHeader(IContainer container)
                            {
                                var titleStyle = TextStyle.Default.FontSize(20).SemiBold().FontColor(Colors.Blue.Darken2);
                                
                                container.Row(row =>
                                {
                                    row.RelativeItem().Column(column =>
                                    {
                                        column.Item().Text("WALLET PASSBOOK STATEMENT").Style(titleStyle);
                                        column.Item().Text(text =>
                                        {
                                            text.Span("Customer: ").SemiBold();
                                            text.Span(string.IsNullOrWhiteSpace(customerName) ? $"ID {publicId}" : customerName);
                                        });
                                        column.Item().Text(text =>
                                        {
                                            text.Span("Generated On: ").SemiBold();
                                            text.Span($"{DateTime.Now:dd MMM yyyy, hh:mm tt}");
                                        });
                                    });
                                });
                            }

                            page.Content().PaddingVertical(1, Unit.Centimetre).Column(col =>
                            {
                                col.Item().Table(tableDesc =>
                                {
                                    tableDesc.ColumnsDefinition(columns =>
                                    {
                                        columns.RelativeColumn(2); // Date
                                        columns.RelativeColumn(1); // Type
                                        columns.RelativeColumn(3); // Source
                                        columns.RelativeColumn(1.5f); // Amount
                                        columns.RelativeColumn(3); // Notes
                                    });

                                    tableDesc.Header(header =>
                                    {
                                        header.Cell().Background(Colors.Blue.Darken2).Padding(5).Text("Date").SemiBold().FontColor(Colors.White);
                                        header.Cell().Background(Colors.Blue.Darken2).Padding(5).Text("Type").SemiBold().FontColor(Colors.White);
                                        header.Cell().Background(Colors.Blue.Darken2).Padding(5).Text("Source").SemiBold().FontColor(Colors.White);
                                        header.Cell().Background(Colors.Blue.Darken2).Padding(5).AlignRight().Text("Amount").SemiBold().FontColor(Colors.White);
                                        header.Cell().Background(Colors.Blue.Darken2).Padding(5).Text("Notes").SemiBold().FontColor(Colors.White);
                                    });

                                    int rowIndex = 0;
                                    foreach (System.Data.DataRow row in table.Rows)
                                    {
                                        var bgColor = rowIndex % 2 == 0 ? Colors.Grey.Lighten4 : Colors.White;
                                        var type = row["TransactionType"].ToString();
                                        var typeColor = type == "Credit" ? Colors.Green.Darken2 : Colors.Red.Darken2;

                                        tableDesc.Cell().Background(bgColor).BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5)
                                            .Text(Convert.ToDateTime(row["CreatedAt"]).ToString("dd-MMM-yyyy hh:mm tt"));
                                            
                                        tableDesc.Cell().Background(bgColor).BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5)
                                            .Text(type).FontColor(typeColor).SemiBold();
                                            
                                        tableDesc.Cell().Background(bgColor).BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5)
                                            .Text(row["Source"].ToString());
                                            
                                        tableDesc.Cell().Background(bgColor).BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5)
                                            .AlignRight().Text(Convert.ToDecimal(row["Amount"]).ToString("C")).SemiBold();
                                            
                                        tableDesc.Cell().Background(bgColor).BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5)
                                            .Text(row["Notes"].ToString()).FontSize(9).FontColor(Colors.Grey.Darken2);

                                        rowIndex++;
                                    }
                                });

                                if (ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
                                {
                                    var summaryRow = ds.Tables[1].Rows[0];
                                    var totalCredit = Convert.ToDecimal(summaryRow["TotalCredit"]).ToString("C");
                                    var totalDebit = Convert.ToDecimal(summaryRow["TotalDebit"]).ToString("C");
                                    var currentBalance = Convert.ToDecimal(summaryRow["CurrentBalance"]).ToString("C");

                                    col.Item().PaddingTop(20).AlignRight().Container().Width(250).Background(Colors.Grey.Lighten4).Border(1).BorderColor(Colors.Grey.Lighten2).Padding(10).Column(summaryCol =>
                                    {
                                        summaryCol.Item().PaddingBottom(5).Text("Account Summary").SemiBold().FontSize(14).FontColor(Colors.Blue.Darken2);
                                        
                                        summaryCol.Item().Row(summaryRow => {
                                            summaryRow.RelativeItem().Text("Total Credit:").SemiBold();
                                            summaryRow.RelativeItem().AlignRight().Text(totalCredit).FontColor(Colors.Green.Darken2).SemiBold();
                                        });
                                        summaryCol.Item().Row(summaryRow => {
                                            summaryRow.RelativeItem().Text("Total Debit:").SemiBold();
                                            summaryRow.RelativeItem().AlignRight().Text(totalDebit).FontColor(Colors.Red.Darken2).SemiBold();
                                        });
                                        summaryCol.Item().PaddingVertical(5).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                                        summaryCol.Item().Row(summaryRow => {
                                            summaryRow.RelativeItem().Text("Current Balance:").SemiBold().FontSize(12);
                                            summaryRow.RelativeItem().AlignRight().Text(currentBalance).SemiBold().FontSize(12).FontColor(Colors.Blue.Darken2);
                                        });
                                    });
                                }
                            });

                            page.Footer().AlignCenter().Text(x =>
                            {
                                x.Span("Page ");
                                x.CurrentPageNumber();
                                x.Span(" of ");
                                x.TotalPages();
                            });
                        });
                    });

                    var safeCustomerName = string.IsNullOrWhiteSpace(customerName) 
                        ? $"Customer_{publicId}" 
                        : string.Join("_", customerName.Split(Path.GetInvalidFileNameChars())).Replace(" ", "_");
                    
                    result.FileContents = document.GeneratePdf();
                    result.ContentType = "application/pdf";
                    result.FileName = $"Wallet_Transactions_{safeCustomerName}.pdf";
                }
                else // Default to CSV
                {
                    var sb = new System.Text.StringBuilder();
                    // Headers
                    var columnNames = new List<string>();
                    foreach (System.Data.DataColumn column in table.Columns)
                    {
                        columnNames.Add(column.ColumnName);
                    }
                    sb.AppendLine(string.Join(",", columnNames));

                    // Rows
                    foreach (System.Data.DataRow row in table.Rows)
                    {
                        var fields = new List<string>();
                        for (int i = 0; i < table.Columns.Count; i++)
                        {
                            var field = row[i].ToString() ?? "";
                            if (field.Contains(",") || field.Contains("\"") || field.Contains("\n"))
                            {
                                field = $"\"{field.Replace("\"", "\"\"")}\"";
                            }
                            fields.Add(field);
                        }
                        sb.AppendLine(string.Join(",", fields));
                    }

                    result.FileContents = System.Text.Encoding.UTF8.GetBytes(sb.ToString());
                    result.ContentType = "text/csv";
                    result.FileName = $"Wallet_Transactions_{publicId}.csv";
                }

                return new ApiResponse<ExportResult>
                {
                    Success = true,
                    Message = "Export generated successfully",
                    StatusCode = 200,
                    Data = result
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<ExportResult>
                {
                    Success = false,
                    Message = "Error exporting transactions: " + ex.Message,
                    StatusCode = 500
                };
            }
        }
    }
}
