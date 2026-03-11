using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class Estabelecimento
{
    public Guid IdEstabelecimento { get; set; }

    public Guid IdCategoria { get; set; }

    public int IdCidade { get; set; }

    public Guid? IdEstabelecimentoSucessor { get; set; }

    public string NomeEstabelecimento { get; set; } = null!;

    public long OsmId { get; set; }

    public decimal MediaAvaliacao { get; set; }

    public bool Verificacao { get; set; }

    public byte StatusEstabelecimento { get; set; }

    public decimal FaixaPreco { get; set; }

    public byte TipoAssinatura { get; set; }

    public virtual ICollection<Assinante> Assinantes { get; set; } = new List<Assinante>();

    public virtual ICollection<EstabelecimentoDono> EstabelecimentoDonos { get; set; } = new List<EstabelecimentoDono>();

    public virtual ICollection<Evento> Eventos { get; set; } = new List<Evento>();

    public virtual ICollection<HistoricoXp> HistoricoXps { get; set; } = new List<HistoricoXp>();

    public virtual ICollection<HorarioFuncionamento> HorarioFuncionamentos { get; set; } = new List<HorarioFuncionamento>();

    public virtual Categorium IdCategoriaNavigation { get; set; } = null!;

    public virtual Cidade IdCidadeNavigation { get; set; } = null!;

    public virtual Estabelecimento? IdEstabelecimentoSucessorNavigation { get; set; }

    public virtual ICollection<Estabelecimento> InverseIdEstabelecimentoSucessorNavigation { get; set; } = new List<Estabelecimento>();

    public virtual ICollection<LinkExterno> LinkExternos { get; set; } = new List<LinkExterno>();

    public virtual ICollection<Midium> Midia { get; set; } = new List<Midium>();

    public virtual ICollection<ModeracaoFila> ModeracaoFilas { get; set; } = new List<ModeracaoFila>();

    public virtual ICollection<RoleItem> RoleItems { get; set; } = new List<RoleItem>();
}
