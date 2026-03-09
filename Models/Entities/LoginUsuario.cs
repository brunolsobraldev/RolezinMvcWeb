using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class LoginUsuario
{
    public Guid IdLoginUsuario { get; set; }

    public Guid IdUsuario { get; set; }

    public string TipoAcao { get; set; } = null!;

    public DateTime? DataAcao { get; set; }

    public string? DescricaoAcao { get; set; }

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
