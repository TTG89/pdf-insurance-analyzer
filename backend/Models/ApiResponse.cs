namespace PdfInsuranceAnalyzer.Models
{
    /// <summary>
    /// Standard response format for our API endpoints
    /// This ensures all our API responses have the same structure
    /// </summary>
    /// <typeparam name="T">The type of data we're returning (generic type)</typeparam>
    public class ApiResponse<T>
    {
        /// <summary>
        /// Whether the operation was successful
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Human-readable message about what happened
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// The actual data being returned (could be a Document, list of Documents, etc.)
        /// </summary>
        public T? Data { get; set; }

        /// <summary>
        /// Any error details if something went wrong
        /// </summary>
        public string? Error { get; set; }

        /// <summary>
        /// Helper method to create a successful response
        /// Static methods can be called without creating an instance of the class
        /// </summary>
        public static ApiResponse<T> SuccessResponse(T data, string message = "Operation completed successfully")
        {
            return new ApiResponse<T>
            {
                Success = true,
                Message = message,
                Data = data
            };
        }

        /// <summary>
        /// Helper method to create an error response
        /// </summary>
        public static ApiResponse<T> ErrorResponse(string error, string message = "An error occurred")
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                Error = error
            };
        }
    }
}