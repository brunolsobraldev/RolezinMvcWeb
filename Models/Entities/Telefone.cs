using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class Telefone
{
    public Guid IdTelefone { get; set; }

    public Guid IdUsuario { get; set; }

    public string Ddi { get; set; } = null!;

    public string? Ddd { get; set; }

    public string Numero { get; set; } = null!;

    public byte TipoTelefone { get; set; }

    public byte StatusTelefone { get; set; }

    public bool Verificado { get; set; }

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
