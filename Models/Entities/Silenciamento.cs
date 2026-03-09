using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class Silenciamento
{
    public Guid IdSilenciador { get; set; }

    public Guid IdSilenciado { get; set; }

    public DateTime? DataCriacao { get; set; }

    public virtual Perfil IdSilenciadoNavigation { get; set; } = null!;

    public virtual Perfil IdSilenciadorNavigation { get; set; } = null!;
}
