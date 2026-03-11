using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class ConquistaProgresso
{
    public int IdConquista { get; set; }

    public Guid IdPerfil { get; set; }

    public int Progresso { get; set; }

    public DateTime? DataAtualizacao { get; set; }

    public virtual Conquistum IdConquistaNavigation { get; set; } = null!;

    public virtual Perfil IdPerfilNavigation { get; set; } = null!;
}
