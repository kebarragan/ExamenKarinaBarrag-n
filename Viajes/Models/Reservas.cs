using System;
using System.Collections.Generic;

namespace Viajes.Models;

public partial class Reservas
{
    public int Id { get; set; }

    public int TuristaId { get; set; }

    public int DestinoId { get; set; }

    public DateTime FechaReserva { get; set; }

    public DateOnly FechaViaje { get; set; }

    public int CantidadPersonas { get; set; }

    public decimal Total { get; set; }

    public virtual Destinos Destino { get; set; } = null!;

    public virtual Turistas Turista { get; set; } = null!;
}
