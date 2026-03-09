using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class Plano
{
    public int IdPlano { get; set; }

    public string NomePlano { get; set; } = null!;

    public decimal Valor { get; set; }

    public int DuracaoDias { get; set; }

    public byte StatusPlano { get; set; }

    public string? Descricao { get; set; }

    public virtual ICollection<Assinante> Assinantes { get; set; } = new List<Assinante>();
}
