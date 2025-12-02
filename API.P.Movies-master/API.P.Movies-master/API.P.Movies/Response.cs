namespace API.P.Movies
{
    public class Response<T>
    {
        public bool success { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }

        // ✔ Método para respuestas exitosas
        public static Response<T> Success(T data, int statusCode = 200, string message = "")
        {
            return new Response<T>()
            {
                success = true,
                StatusCode = statusCode,
                Message = message,
                Data = data
            };
        }

        // ✔ Método para errores
        public static Response<T> Fail(string message, int statusCode = 400)
        {
            return new Response<T>()
            {
                success = false,
                StatusCode = statusCode,
                Message = message,
                Data = default
            };
        }
    }
}




