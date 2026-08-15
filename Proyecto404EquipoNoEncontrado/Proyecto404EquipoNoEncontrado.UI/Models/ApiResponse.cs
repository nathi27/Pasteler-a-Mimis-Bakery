
namespace Proyecto404EquipoNoEncontrado.UI.Models
{
    public class ApiResponse<T>
    {
        public bool EsValido { get; set; }
        public string Mensaje { get; set; }
        public T Datos { get; set; }

        public static ApiResponse<T> Success(T data, string mensaje = "Operación exitosa")
        {
            return new ApiResponse<T>
            {
                EsValido = true,
                Mensaje = mensaje,
                Datos = data
            };
        }

        public static ApiResponse<T> Failure(string mensaje)
        {
            return new ApiResponse<T>
            {
                EsValido = false,
                Mensaje = mensaje,
                Datos = default(T)
            };
        }
    }
}