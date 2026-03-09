using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class Cidade
{
    public int IdCidade { get; set; }

    public string Cidade1 { get; set; } = null!;

    public string Estado { get; set; } = null!;

    public virtual ICollection<Estabelecimento> Estabelecimentos { get; set; } = new List<Estabelecimento>();

    public virtual ICollection<Evento> Eventos { get; set; } = new List<Evento>();
}
