using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class UsuarioPapel
{
    public Guid IdUsuario { get; set; }

    public int IdPapel { get; set; }

    public DateTime? DataVinculo { get; set; }

    public virtual Papel IdPapelNavigation { get; set; } = null!;

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
