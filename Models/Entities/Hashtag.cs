using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class Hashtag
{
    public int IdHashtag { get; set; }

    public string NomeHashtag { get; set; } = null!;

    public byte StatusHashtag { get; set; }

    public virtual ICollection<PublicacaoHashtag> PublicacaoHashtags { get; set; } = new List<PublicacaoHashtag>();
}
