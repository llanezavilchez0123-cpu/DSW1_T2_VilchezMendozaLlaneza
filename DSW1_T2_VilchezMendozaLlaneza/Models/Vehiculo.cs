using System.ComponentModel.DataAnnotations;

namespace DSW1_T2_VilchezMendozaLlaneza.Models;

public class Vehiculo
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ingrese la placa")]
    [StringLength(10)]
    public string Placa { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingrese la marca")]
    [StringLength(60)]
    public string Marca { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingrese el modelo")]
    [StringLength(60)]
    public string Modelo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingrese el año")]
    [Display(Name = "Año")]
    [Range(1886, 2027, ErrorMessage = "Ingrese un año válido")]
    public int Anio { get; set; }

    [Required(ErrorMessage = "Ingrese el precio")]
    [Range(0.01, 99999999.99,
        ErrorMessage = "Ingrese un precio válido mayor que cero")]
    public decimal Precio { get; set; }

    [Required(ErrorMessage = "Seleccione el estado")]
    [RegularExpression("^(Disponible|Reservado|Mantenimiento)$",
        ErrorMessage = "Seleccione un estado válido")]
    public string Estado { get; set; } = string.Empty;
}