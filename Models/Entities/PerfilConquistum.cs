using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class PerfilConquistum
{
    public Guid IdPerfil { get; set; }

    public int IdConquista { get; set; }

    public DateTime? DataConquista { get; set; }

    public virtual Conquistum IdConquistaNavigation { get; set; } = null!;

    public virtual Perfil IdPerfilNavigation { get; set; } = null!;
}
