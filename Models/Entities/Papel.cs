using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class Papel
{
    public int IdPapel { get; set; }

    public string NomePapel { get; set; } = null!;

    public byte StatusPapel { get; set; }

    public virtual ICollection<PapelPermissao> PapelPermissaos { get; set; } = new List<PapelPermissao>();

    public virtual ICollection<UsuarioPapel> UsuarioPapels { get; set; } = new List<UsuarioPapel>();
}
