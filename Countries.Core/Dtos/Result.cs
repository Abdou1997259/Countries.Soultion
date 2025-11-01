namespace Countries.Core.Dtos
{
    public class Result<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public List<string> Errors { get; set; } = new List<string>();

        public static Result<T> Ok(T? data = default, string message = "Success")
        {
            return new Result<T>
            {
                Success = true,
                Message = message,
                Data = data
            };
        }

        public static Result<T> Fail(string message = "Failed", T? data = default)
        {
            return new Result<T>
            {
                Success = false,
                Message = message,
                Data = data
            };
        }

        public static Result<T> FailWithErrors(string message = "Failed", List<string>? errors = null)
        {
            return new Result<T>
            {
                Success = false,
                Message = message,
                Errors = errors ?? new List<string>()
            };
        }
    }
}
