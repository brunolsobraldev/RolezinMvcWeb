using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class CurtidaComentario
{
    public Guid IdPerfil { get; set; }

    public Guid IdComentario { get; set; }

    public DateTime? DataCurtida { get; set; }

    public virtual Comentario IdComentarioNavigation { get; set; } = null!;

    public virtual Perfil IdPerfilNavigation { get; set; } = null!;
}
