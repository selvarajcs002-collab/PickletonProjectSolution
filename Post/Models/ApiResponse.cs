namespace PickleonProjectSolution.Post.Models
{
    public class ApiResponse<T>
    {
        public int Status { get; set; }
        public string Message { get; set; }
        public T? Data { get; set; }

        public ApiResponse(int status, string message, T? data = default)
        {
            Status = status;
            Message = message;
            Data = data;
        }

        public static ApiResponse<T> Success(string message, T? data = default)
        {
            return new ApiResponse<T>(1, message, data);
        }

        public static ApiResponse<T> Failure(string message, T? data = default)
        {
            return new ApiResponse<T>(0, message, data);
        }
    }
}
