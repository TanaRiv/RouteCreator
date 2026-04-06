namespace RouteCreator.Models;

/// <summary>
/// Representa un punto geográfico dentro de una ruta,
/// que puede tener una o varias fotos asociadas tomadas en ese lugar.
/// </summary>
public class PuntoRuta
{
    /// <summary>
    /// Identificador único del punto. Se genera automáticamente.
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Latitud GPS del punto.
    /// </summary>
    public double Latitud { get; set; }

    /// <summary>
    /// Longitud GPS del punto.
    /// </summary>
    public double Longitud { get; set; }

    /// <summary>
    /// Título o etiqueta visible en el mapa para este punto.
    /// Si está vacío, se usará el nombre del archivo de la primera foto.
    /// </summary>
    public string Titulo { get; set; } = string.Empty;

    /// <summary>
    /// Orden del punto dentro de la ruta (para ordenar cronológicamente).
    /// </summary>
    public int Orden { get; set; }

    /// <summary>
    /// Fotos asociadas a este punto geográfico.
    /// </summary>
    public List<FotoPunto> Fotos { get; set; } = new();
}