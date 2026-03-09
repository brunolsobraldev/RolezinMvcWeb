using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class EstabelecimentoDono
{
    public Guid IdUsuario { get; set; }

    public Guid IdEstabelecimento { get; set; }

    public string DocumentoComprobatorioUrl { get; set; } = null!;

    public DateTime? DataVinculo { get; set; }

    public byte StatusVinculo { get; set; }

    public virtual Estabelecimento IdEstabelecimentoNavigation { get; set; } = null!;

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
