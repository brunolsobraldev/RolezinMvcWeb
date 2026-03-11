using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class RolePublicacao
{
    public Guid IdRolePublicacao { get; set; }

    public Guid IdPublicacao { get; set; }

    public string Titulo { get; set; } = null!;

    public string Descricao { get; set; } = null!;

    public byte StatusRolePublicacao { get; set; }

    public virtual Publicacao IdPublicacaoNavigation { get; set; } = null!;

    public virtual ICollection<RoleItem> RoleItems { get; set; } = new List<RoleItem>();
}
