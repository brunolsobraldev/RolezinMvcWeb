using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class LinkExterno
{
    public Guid IdLink { get; set; }

    public int IdTipoLink { get; set; }

    public Guid? IdPerfil { get; set; }

    public Guid? IdEstabelecimento { get; set; }

    public string LinkExternoUrl { get; set; } = null!;

    public byte Ordem { get; set; }

    public virtual Estabelecimento? IdEstabelecimentoNavigation { get; set; }

    public virtual Perfil? IdPerfilNavigation { get; set; }

    public virtual TipoLink IdTipoLinkNavigation { get; set; } = null!;
}
