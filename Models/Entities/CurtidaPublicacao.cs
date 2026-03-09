using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class CurtidaPublicacao
{
    public Guid IdPerfil { get; set; }

    public Guid IdPublicacao { get; set; }

    public DateTime? DataCurtida { get; set; }

    public virtual Perfil IdPerfilNavigation { get; set; } = null!;

    public virtual Publicacao IdPublicacaoNavigation { get; set; } = null!;
}
