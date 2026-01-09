namespace School.Application.Common;

    public class Result<T> : Result
    {
        public T? Data { get; private set; }

        private Result(bool success, string message, T? data):base(success, message)
        {
            Data = data;
        }

        public static Result<T> Ok(T data, string message = "Success")
            => new Result<T>(true, message, data);

        public static new Result<T> Fail(string message)
            => new Result<T>(false, message, default);
    }
