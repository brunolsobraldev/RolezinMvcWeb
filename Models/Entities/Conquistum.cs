using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class Conquistum
{
    public int IdConquista { get; set; }

    public string NomeConquista { get; set; } = null!;

    public string DescricaoConquista { get; set; } = null!;

    public string? ImagemConquistaUrl { get; set; }

    public byte TipoConquista { get; set; }

    public int ValorConquista { get; set; }

    public byte StatusConquista { get; set; }

    public virtual ICollection<ConquistaProgresso> ConquistaProgressos { get; set; } = new List<ConquistaProgresso>();

    public virtual ICollection<Notificacao> Notificacaos { get; set; } = new List<Notificacao>();

    public virtual ICollection<PerfilConquistum> PerfilConquista { get; set; } = new List<PerfilConquistum>();
}
