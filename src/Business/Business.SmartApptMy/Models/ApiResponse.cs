using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.SmartApptMy.Models
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public string? Error { get; set; }
        public int StatusCode {  get; set; }

        public ApiResponse(bool success, string message, T? data, string? error = null, int statusCode = 200)
        {
            Success = success;
            Message = message;
            Data = data;
            Error = error;
            StatusCode = statusCode;
        }

        public static ApiResponse<T> SuccessResponse(T data, string message = "Request successful", int statusCode = 200)
        {
            return new ApiResponse<T>(true, message, data, null, statusCode);
        }

        public static ApiResponse<T> ErrorResponse(string message = "Request failed", string? error = null, int statusCode = 500)
        {
            return new ApiResponse<T>(false, message, default, error, statusCode);
        }

        public static ApiResponse<T> NotFound(string message = "Not Found")
        {
            return new ApiResponse<T>(false, message, default, null, 404);
        }

        public static ApiResponse<T> ValidationError(string message, string? error = null)
        {
            return new ApiResponse<T>(false, message, default, error, 400);
        }
    }
}
