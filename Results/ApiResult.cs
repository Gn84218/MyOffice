namespace MyOffice.Results
{
    public class ApiResult<T>
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; } = "";
        public T? Data { get; set; }

        public static ApiResult<T> Ok(T data)
        {
            return new ApiResult<T>
            {
                Success = true,
                StatusCode = 200,
                Message = "Success",
                Data = data
            };
        }

        public static ApiResult<T> Created(T data)
        {
            return new ApiResult<T>
            {
                Success = true,
                StatusCode = 201,
                Message = "Created",
                Data = data
            };
        }

        public static ApiResult<T> NoContent()
        {
            return new ApiResult<T>
            {
                Success = true,
                StatusCode = 204,
                Message = "No Content"
            };
        }

        public static ApiResult<T> BadRequest(string message)
        {
            return new ApiResult<T>
            {
                Success = false,
                StatusCode = 400,
                Message = message
            };
        }

        public static ApiResult<T> NotFound(string message)
        {
            return new ApiResult<T>
            {
                Success = false,
                StatusCode = 404,
                Message = message
            };
        }

        public static ApiResult<T> Error(string message)
        {
            return new ApiResult<T>
            {
                Success = false,
                StatusCode = 500,
                Message = message
            };
        }
    }
}
