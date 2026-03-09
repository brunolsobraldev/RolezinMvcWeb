using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class RoleItemDetalhe
{
    public Guid IdRoleItem { get; set; }

    public string? Descricao { get; set; }

    public decimal? ValorGasto { get; set; }

    public byte? NivelLotacao { get; set; }

    public bool? FoiGratuito { get; set; }

    public virtual RoleItem IdRoleItemNavigation { get; set; } = null!;
}
