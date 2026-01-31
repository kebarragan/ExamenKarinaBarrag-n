using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Viajes.Models;

public partial class Destinos
{
    public int Id { get; set; }
    [Required(ErrorMessage = "El campo es requerido")]
    public string Nombre { get; set; } = null!;
    [Required(ErrorMessage = "El campo es requerido")]
    public string Pais { get; set; } = null!;

    public string? Descripcion { get; set; }

    public decimal Costo { get; set; }

    public virtual ICollection<Reservas> Reservas { get; set; } = new List<Reservas>();
}
