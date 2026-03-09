using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class TermoAceiteUsuario
{
    public Guid IdUsuario { get; set; }

    public int IdTermo { get; set; }

    public DateTime? DataAceite { get; set; }

    public virtual TermoUso IdTermoNavigation { get; set; } = null!;

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
