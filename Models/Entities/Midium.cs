using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class Midium
{
    public Guid IdMidia { get; set; }

    public Guid? IdRoleItem { get; set; }

    public Guid? IdPublicacao { get; set; }

    public Guid? IdEstabelecimento { get; set; }

    public string MidiaUrl { get; set; } = null!;

    public string? TextoAlt { get; set; }

    public byte StatusMidia { get; set; }

    public int Ordem { get; set; }

    public virtual Estabelecimento? IdEstabelecimentoNavigation { get; set; }

    public virtual Publicacao? IdPublicacaoNavigation { get; set; }

    public virtual RoleItem? IdRoleItemNavigation { get; set; }
}
