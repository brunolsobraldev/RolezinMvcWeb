using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class Bloqueio
{
    public Guid IdBloqueador { get; set; }

    public Guid IdBloqueado { get; set; }

    public DateTime? DataCriacao { get; set; }

    public virtual Perfil IdBloqueadoNavigation { get; set; } = null!;

    public virtual Perfil IdBloqueadorNavigation { get; set; } = null!;
}
