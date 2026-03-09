using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class Categorium
{
    public Guid IdCategoria { get; set; }

    public string NomeCategoria { get; set; } = null!;

    public byte StatusCategoria { get; set; }

    public virtual ICollection<Estabelecimento> Estabelecimentos { get; set; } = new List<Estabelecimento>();

    public virtual ICollection<Evento> Eventos { get; set; } = new List<Evento>();
}
