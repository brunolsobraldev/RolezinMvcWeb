using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class Permissao
{
    public int IdPermissao { get; set; }

    public string ChavePermissao { get; set; } = null!;

    public string DescricaoPermissao { get; set; } = null!;

    public virtual ICollection<PapelPermissao> PapelPermissaos { get; set; } = new List<PapelPermissao>();
}
