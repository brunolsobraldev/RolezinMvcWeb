using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class PerfilProgresso
{
    public Guid IdPerfil { get; set; }

    public int ProgressoTotal { get; set; }

    public int ProgressoNivel { get; set; }

    public DateTime? DataAtualizacao { get; set; }

    public virtual Perfil IdPerfilNavigation { get; set; } = null!;
}
