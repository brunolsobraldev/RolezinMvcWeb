using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class InteressePerfil
{
    public int IdHashtag { get; set; }

    public Guid IdPerfil { get; set; }

    public byte Origem { get; set; }

    public DateTime? DataVinculo { get; set; }

    public byte StatusInteresse { get; set; }

    public virtual Hashtag IdHashtagNavigation { get; set; } = null!;

    public virtual Perfil IdPerfilNavigation { get; set; } = null!;
}
