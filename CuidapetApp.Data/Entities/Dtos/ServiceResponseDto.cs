namespace CuidapetApp.Data.Entities.Dtos
{
    /// <summary>Respuesta simple (éxito o error) para acciones del panel.</summary>
    public class ServiceResponseDto
    {
        public bool HasError { get; set; }
        public string? Error { get; set; }
        public string? Message { get; set; }

        public static ServiceResponseDto Ok(string message) => new() { Message = message };
        public static ServiceResponseDto Fail(string error) => new() { HasError = true, Error = error };
    }
}
