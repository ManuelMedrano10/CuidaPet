namespace CuidapetApp.Data.Entities.Dtos
{
    public class InventarioResultDto<T>
    {
        public bool Exito { get; set; }
        public string? Mensaje { get; set; }
        public T? Data { get; set; }

        public static InventarioResultDto<T> Ok(T data, string? mensaje = null) =>
            new() { Exito = true, Data = data, Mensaje = mensaje };

        public static InventarioResultDto<T> Fail(string mensaje) =>
            new() { Exito = false, Mensaje = mensaje };
    }
}