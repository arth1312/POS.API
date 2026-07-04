namespace POS.Models
{
    /// <summary>
    /// Generic API response wrapper.
    /// </summary>
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public T? Data { get; set; }
        public List<string> Errors { get; set; } = new();
        public int StatusCode { get; set; }
        public string CorrelationId { get; set; } = Guid.NewGuid().ToString();
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public int? TotalRecords { get; set; }
        public object? Summary { get; set; }

        // ── Success Responses ──────────────────────────────────────
        
        public static ApiResponse<T> Ok(T data, string message = "Success", int? totalRecords = null, object? summary = null)
            => new() { Success = true, StatusCode = 200, Message = message, Data = data, TotalRecords = totalRecords, Summary = summary };

        public static ApiResponse<T> Created(T data, string message = "Created successfully.")
            => new() { Success = true, StatusCode = 201, Message = message, Data = data };

        public static ApiResponse<T> NoContent(string message = "Operation completed.")
            => new() { Success = true, StatusCode = 204, Message = message };

        public static ApiResponse<T> SuccessResult(T data, string message, int statusCode, int? totalRecords = null, object? summary = null)
            => new() { Success = true, StatusCode = statusCode, Message = message, Data = data, TotalRecords = totalRecords, Summary = summary };

        // ── Error Responses ────────────────────────────────────────

        public static ApiResponse<T> BadRequest(string message, List<string>? errors = null)
            => new() { Success = false, StatusCode = 400, Message = message, Errors = errors ?? new() };

        public static ApiResponse<T> NotFound(string message = "Not found.")
            => new() { Success = false, StatusCode = 404, Message = message };

        public static ApiResponse<T> ServerError(string message = "An unexpected error occurred.")
            => new() { Success = false, StatusCode = 500, Message = message };

        // ── SP-driven response (preserves actual status code) ─────

        /// <summary>
        /// Build a response from a stored-procedure result. Preserves the SP's actual status code
        /// (201, 204, 404, 409, etc.) and infers <see cref="Success"/> from the 2xx range.
        /// </summary>
        public static ApiResponse<T> FromSP(T? data, int statusCode, string message, int? totalRecords = null, object? summary = null)
            => new()
            {
                Success = statusCode >= 200 && statusCode < 300,
                StatusCode = statusCode,
                Message = message,
                Data = data,
                TotalRecords = totalRecords,
                Summary = summary
            };
    }

}
