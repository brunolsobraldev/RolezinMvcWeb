using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class Relacionamento
{
    public Guid IdSeguidor { get; set; }

    public Guid IdSeguido { get; set; }

    public DateTime? DataCriacao { get; set; }

    public virtual Perfil IdSeguidoNavigation { get; set; } = null!;

    public virtual Perfil IdSeguidorNavigation { get; set; } = null!;
}
