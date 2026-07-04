using System;
using System.Collections.Generic;
using System.Data;
using System.Text.Json;
using System.Threading.Tasks;
using POS.Helpers;
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Services.Implementation
{
    public class ProductRecipeService : IProductRecipeService
    {
        private readonly GeneralFunctions _gf;

        public ProductRecipeService(GeneralFunctions generalFunctions)
        {
            _gf = generalFunctions;
        }

        public async Task<ApiResponse<List<ProductDropdownResponse>>> GetProductDropdownAsync(string? productType = null)
        {
            try
            {
                var parameters = new Dictionary<string, string>();
                if (!string.IsNullOrEmpty(productType))
                    parameters.Add("ProductType", productType);

                var ds = await _gf.GetDataSetFromParamsAsync("USP_ProductDropdown_Get", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<List<ProductDropdownResponse>> { Success = false, Message = "No response from database", StatusCode = 500 };

                var t0 = ds.Tables[0];
                bool isErrorShape = t0.Columns.Contains("StatusCode") && !t0.Columns.Contains("Name");
                if (isErrorShape && t0.Rows.Count > 0)
                {
                    var row = t0.Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "SP error";
                    return ApiResponse<List<ProductDropdownResponse>>.FromSP(null, statusCode, message);
                }

                var items = DataRowToObject.CreateListFromTable<ProductDropdownResponse>(t0);
                
                string statusMessage = "Success";
                int status = 200;
                if (ds.Tables.Count > 1 && ds.Tables[1].Columns.Contains("StatusCode"))
                {
                     var sRow = ds.Tables[1].Rows[0];
                     status = Convert.ToInt32(sRow["StatusCode"]);
                     statusMessage = sRow["StatusMessage"]?.ToString() ?? "Success";
                }

                return ApiResponse<List<ProductDropdownResponse>>.FromSP(items, status, statusMessage);
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<ProductDropdownResponse>>
                {
                    Success = false,
                    Message = "Error fetching product dropdown",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<object>> SaveRecipeAsync(ProductRecipeRequest request, string createdBy)
        {
            try
            {
                var headerJson = JsonSerializer.Serialize(request.RawMaterials);

                var parameters = new Dictionary<string, string>
                {
                    { "FinishProductPublicId", request.FinishProductPublicId.ToString() },
                    { "HeaderJson", headerJson },
                    { "CreatedBy", createdBy }
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_ProductRecipe_Save", parameters);

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    return new ApiResponse<object> { Success = false, Message = "No response from database", StatusCode = 500 };

                if (ds.Tables[0].Columns.Contains("StatusCode") && ds.Tables[0].Rows.Count > 0)
                {
                    var row = ds.Tables[0].Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    return ApiResponse<object>.FromSP(null, statusCode, message);
                }
                else
                {
                    return new ApiResponse<object> { Success = false, Message = "Invalid SP response", StatusCode = 500 };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<object>
                {
                    Success = false,
                    Message = "Error saving recipe",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<List<ProductRecipeResponse>>> GetRecipeAsync(Guid finishProductPublicId)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "FinishProductPublicId", finishProductPublicId.ToString() }
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_ProductRecipe_Get", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<List<ProductRecipeResponse>> { Success = false, Message = "No response from database", StatusCode = 500 };

                var t0 = ds.Tables[0];
                bool isErrorShape = t0.Columns.Contains("StatusCode") && !t0.Columns.Contains("RecipeID");
                
                if (isErrorShape && t0.Rows.Count > 0)
                {
                    var row = t0.Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "SP error";
                    return ApiResponse<List<ProductRecipeResponse>>.FromSP(null, statusCode, message);
                }

                var items = DataRowToObject.CreateListFromTable<ProductRecipeResponse>(t0);

                string statusMessage = "Success";
                int status = 200;
                if (ds.Tables.Count > 1 && ds.Tables[1].Columns.Contains("StatusCode"))
                {
                     var sRow = ds.Tables[1].Rows[0];
                     status = Convert.ToInt32(sRow["StatusCode"]);
                     statusMessage = sRow["StatusMessage"]?.ToString() ?? "Success";
                }

                return ApiResponse<List<ProductRecipeResponse>>.FromSP(items, status, statusMessage);
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<ProductRecipeResponse>>
                {
                    Success = false,
                    Message = "Error fetching recipe",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<object>> DeleteRecipeAsync(Guid finishProductPublicId)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "FinishProductPublicId", finishProductPublicId.ToString() }
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_ProductRecipe_Delete", parameters);

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    return new ApiResponse<object> { Success = false, Message = "No response from database", StatusCode = 500 };

                if (ds.Tables[0].Columns.Contains("StatusCode") && ds.Tables[0].Rows.Count > 0)
                {
                    var row = ds.Tables[0].Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    return ApiResponse<object>.FromSP(null, statusCode, message);
                }
                else
                {
                    return new ApiResponse<object> { Success = false, Message = "Invalid SP response", StatusCode = 500 };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<object>
                {
                    Success = false,
                    Message = "Error deleting recipe",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }
    }
}
