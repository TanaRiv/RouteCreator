namespace RouteCreator.Models;

/// <summary>
/// Representa una foto individual con sus metadatos GPS extraídos del EXIF.
/// </summary>
public class FotoPunto
{
    /// <summary>
    /// Ruta completa al archivo de imagen en el dispositivo.
    /// </summary>
    public string RutaArchivo { get; set; } = string.Empty;

    /// <summary>
    /// Nombre del archivo de imagen (solo el nombre, sin la ruta).
    /// </summary>
    public string NombreArchivo { get; set; } = string.Empty;

    /// <summary>
    /// Latitud GPS extraída del EXIF de la foto.
    /// </summary>
    public double Latitud { get; set; }

    /// <summary>
    /// Longitud GPS extraída del EXIF de la foto.
    /// </summary>
    public double Longitud { get; set; }

    /// <summary>
    /// Fecha y hora en que se tomó la foto (extraída del EXIF).
    /// Nullable porque no todas las fotos tienen este dato.
    /// </summary>
    public DateTime? FechaHora { get; set; }

    /// <summary>
    /// Indica si esta foto tiene coordenadas GPS válidas.
    /// </summary>
    public bool TieneGps => Latitud != 0 && Longitud != 0;
}