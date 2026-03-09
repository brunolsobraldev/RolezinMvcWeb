using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class TipoLink
{
    public int IdTipoLink { get; set; }

    public string NomeTipo { get; set; } = null!;

    public string IconeUrl { get; set; } = null!;

    public virtual ICollection<LinkExterno> LinkExternos { get; set; } = new List<LinkExterno>();
}
