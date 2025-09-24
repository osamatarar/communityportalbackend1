namespace CommunityPortal.Controllers
{
    public class ApiResponse
    {
        public bool IsSuccess { get; set; }
        public object Result { get; set; }
        public string? ErrorMessage { get; set; }

        public static ApiResponse Success(object result) => new ApiResponse { IsSuccess = true, Result = result };
        public static ApiResponse Fail(string message) => new ApiResponse { IsSuccess = false, ErrorMessage = message };
    }

}
