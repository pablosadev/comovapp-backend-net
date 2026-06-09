namespace VappApi.Models;

public class Pedido
{
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string Producto { get; set; } = string.Empty;
    public string FechaCreacion { get; set; } = string.Empty;
}