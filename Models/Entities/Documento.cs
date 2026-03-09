using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class Documento
{
    public Guid IdDocumento { get; set; }

    public Guid IdUsuario { get; set; }

    public string NomeCompleto { get; set; } = null!;

    public string Cpf { get; set; } = null!;

    public DateOnly DataNascimento { get; set; }

    public byte? StatusDocumento { get; set; }

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
