
namespace CuidapetApp.Data.Entities.Dtos
{
    public class SeguimientoResponseDto
    {
        public bool HasError { get; set; }

        public string Message { get; set; } = string.Empty;

        public static SeguimientoResponseDto Success(string message)
        {
            return new SeguimientoResponseDto
            {
                HasError = false,
                Message = message
            };
        }

        public static SeguimientoResponseDto Fail(string message)
        {
            return new SeguimientoResponseDto
            {
                HasError = true,
                Message = message
            };
        }
    }
}
