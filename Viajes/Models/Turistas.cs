using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Viajes.Models;

public partial class Turistas
{
    public int Id { get; set; }
    [Required(ErrorMessage = "El campo es requerido")]
    public string Nombre { get; set; } = null!;
    [Required(ErrorMessage = "El campo es requerido")]
    public string Apellido { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Telefono { get; set; }

    public virtual ICollection<Reservas> Reservas { get; set; } = new List<Reservas>();
}
