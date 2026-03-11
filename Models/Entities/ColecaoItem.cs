using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class ColecaoItem
{
    public Guid IdColecao { get; set; }

    public Guid? IdEvento { get; set; }

    public Guid? IdPublicacao { get; set; }

    public Guid? IdEstabelecimento { get; set; }

    public DateTime? DataAdicao { get; set; }

    public virtual Colecao IdColecaoNavigation { get; set; } = null!;

    public virtual Estabelecimento? IdEstabelecimentoNavigation { get; set; }

    public virtual Evento? IdEventoNavigation { get; set; }

    public virtual Publicacao? IdPublicacaoNavigation { get; set; }
}
