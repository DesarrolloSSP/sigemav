using System;
using System.Collections.Generic;

namespace SIGEMAV.Models.Entities;

public partial class SubArea
{
    public int SubAreaId { get; set; }

    public string SubAreaNombre { get; set; } = null!;

    public int AreaId { get; set; }

    public bool Activo { get; set; }

    public DateTime FechaCreacion { get; set; }

    public virtual Area Area { get; set; } = null!;

    public virtual ICollection<PermisoUsuario> PermisoUsuarios { get; set; } = new List<PermisoUsuario>();
}
