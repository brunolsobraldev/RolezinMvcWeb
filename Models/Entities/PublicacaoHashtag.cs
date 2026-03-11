using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class PublicacaoHashtag
{
    public Guid IdPublicacao { get; set; }

    public int IdHashtag { get; set; }

    public DateTime? DataVinculo { get; set; }

    public virtual Hashtag IdHashtagNavigation { get; set; } = null!;

    public virtual Publicacao IdPublicacaoNavigation { get; set; } = null!;
}
