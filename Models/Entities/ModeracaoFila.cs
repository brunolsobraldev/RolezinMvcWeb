using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class ModeracaoFila
{
    public Guid IdModeracao { get; set; }

    public Guid? IdModeradorResponsavel { get; set; }

    public Guid? IdPublicacaoAlvo { get; set; }

    public Guid? IdComentarioAlvo { get; set; }

    public Guid? IdPerfilAlvo { get; set; }

    public Guid? IdEstabelecimentoAlvo { get; set; }

    public decimal ScoreIa { get; set; }

    public string MotivoIa { get; set; } = null!;

    public byte StatusModificacao { get; set; }

    public DateTime? DataCriacao { get; set; }

    public virtual Comentario? IdComentarioAlvoNavigation { get; set; }

    public virtual Estabelecimento? IdEstabelecimentoAlvoNavigation { get; set; }

    public virtual Usuario? IdModeradorResponsavelNavigation { get; set; }

    public virtual Perfil? IdPerfilAlvoNavigation { get; set; }

    public virtual Publicacao? IdPublicacaoAlvoNavigation { get; set; }
}
