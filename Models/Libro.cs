namespace Programacion_nivel_1.Models;

public class Libro
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Autor { get; set; } = string.Empty;
    public string AnioPublicacion { get; set; } = string.Empty;
    public string Editorial { get; set; } = string.Empty; // Planeta, Fondo de Cultura, etc.
}