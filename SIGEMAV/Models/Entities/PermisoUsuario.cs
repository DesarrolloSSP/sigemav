using System;
using System.Collections.Generic;

namespace SIGEMAV.Models.Entities;

public partial class PermisoUsuario
{
    public int IdPermisoUsuario { get; set; }

    public Guid IdUsuario { get; set; }

    public Guid IdRole { get; set; }

    public int SubAreaId { get; set; }

    public bool Activo { get; set; }

    public DateTime FechaCreacion { get; set; }

    public virtual SubArea SubArea { get; set; } = null!;
}
