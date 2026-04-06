namespace RouteCreator.Models;

/// <summary>
/// Representa una ruta completa formada por puntos geolocalizados
/// extraídos de fotos con datos GPS.
/// </summary>
public class Ruta
{
    /// <summary>
    /// Identificador único de la ruta. Se genera automáticamente.
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Nombre descriptivo de la ruta (ej. "Visita al museo, Madrid").
    /// </summary>
    public string Nombre { get; set; } = string.Empty;

    /// <summary>
    /// Descripción opcional de la ruta.
    /// </summary>
    public string Descripcion { get; set; } = string.Empty;

    /// <summary>
    /// Fecha en que se creó la ruta en la app.
    /// </summary>
    public DateTime FechaCreacion { get; set; } = DateTime.Now;

    /// <summary>
    /// Puntos que forman la ruta, ordenados cronológicamente.
    /// </summary>
    public List<PuntoRuta> Puntos { get; set; } = new();

    /// <summary>
    /// Número total de puntos en la ruta.
    /// </summary>
    public int TotalPuntos => Puntos.Count;

    /// <summary>
    /// Número total de fotos en toda la ruta.
    /// </summary>
    public int TotalFotos => Puntos.Sum(p => p.Fotos.Count);

    /// <summary>
    /// Fecha de la foto más antigua de la ruta (inicio del recorrido).
    /// </summary>
    public DateTime? FechaInicio => Puntos
        .SelectMany(p => p.Fotos)
        .Where(f => f.FechaHora.HasValue)
        .OrderBy(f => f.FechaHora)
        .FirstOrDefault()?.FechaHora;

    /// <summary>
    /// Fecha de la foto más reciente de la ruta (fin del recorrido).
    /// </summary>
    public DateTime? FechaFin => Puntos
        .SelectMany(p => p.Fotos)
        .Where(f => f.FechaHora.HasValue)
        .OrderByDescending(f => f.FechaHora)
        .FirstOrDefault()?.FechaHora;
}