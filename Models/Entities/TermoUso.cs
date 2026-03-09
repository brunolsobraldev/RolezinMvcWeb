using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class TermoUso
{
    public int IdTermo { get; set; }

    public string Versao { get; set; } = null!;

    public string Conteudo { get; set; } = null!;

    public DateTime? DataPublicacao { get; set; }

    public bool? Obrigatorio { get; set; }

    public virtual ICollection<TermoAceiteUsuario> TermoAceiteUsuarios { get; set; } = new List<TermoAceiteUsuario>();
}
