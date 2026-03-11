using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class PapelPermissao
{
    public int IdPapel { get; set; }

    public int IdPermissao { get; set; }

    public DateTime DataVinculo { get; set; }

    public virtual Papel IdPapelNavigation { get; set; } = null!;

    public virtual Permissao IdPermissaoNavigation { get; set; } = null!;
}
