using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class Evento
{
    public Guid IdEvento { get; set; }

    public Guid IdEstabelecimento { get; set; }

    public Guid IdPerfilCriador { get; set; }

    public Guid IdCategoria { get; set; }

    public int IdCidade { get; set; }

    public string Nome { get; set; } = null!;

    public string? Descricao { get; set; }

    public DateTime DataInicio { get; set; }

    public DateTime DataFim { get; set; }

    public decimal? MediaAvaliacao { get; set; }

    public long QuantidadeAvaliacao { get; set; }

    public bool Recorente { get; set; }

    public byte? StatusEvento { get; set; }

    public string? Verificacao { get; set; }

    public virtual ICollection<Denuncium> Denuncia { get; set; } = new List<Denuncium>();

    public virtual Categorium IdCategoriaNavigation { get; set; } = null!;

    public virtual Cidade IdCidadeNavigation { get; set; } = null!;

    public virtual Estabelecimento IdEstabelecimentoNavigation { get; set; } = null!;

    public virtual Perfil IdPerfilCriadorNavigation { get; set; } = null!;

    public virtual ICollection<Notificacao> Notificacaos { get; set; } = new List<Notificacao>();

    public virtual ICollection<RoleItem> RoleItems { get; set; } = new List<RoleItem>();
}
