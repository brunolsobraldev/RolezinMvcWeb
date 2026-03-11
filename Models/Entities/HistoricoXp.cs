using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class HistoricoXp
{
    public Guid IdHistoricoXp { get; set; }

    public Guid IdPerfil { get; set; }

    public Guid? IdPublicacao { get; set; }

    public Guid? IdEstabelecimento { get; set; }

    public Guid? IdComentario { get; set; }

    public int QuantidadeXp { get; set; }

    public string Motivo { get; set; } = null!;

    public DateTime DataGanho { get; set; }

    public virtual Comentario? IdComentarioNavigation { get; set; }

    public virtual Estabelecimento? IdEstabelecimentoNavigation { get; set; }

    public virtual Perfil IdPerfilNavigation { get; set; } = null!;

    public virtual Publicacao? IdPublicacaoNavigation { get; set; }
}
