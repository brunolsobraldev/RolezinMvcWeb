using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class PublicacaoEstatistica
{
    public Guid IdPublicacao { get; set; }

    public long? QuantidadeCurtidas { get; set; }

    public long? QuantidadeComentarios { get; set; }

    public virtual Publicacao IdPublicacaoNavigation { get; set; } = null!;
}
