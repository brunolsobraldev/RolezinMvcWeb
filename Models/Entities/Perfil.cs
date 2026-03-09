using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class Perfil
{
    public Guid IdPerfil { get; set; }

    public Guid IdUsuario { get; set; }

    public string? ImagemPerfilUrl { get; set; }

    public string? Biografia { get; set; }

    public int QuantidadeConquistas { get; set; }

    public byte StatusPerfil { get; set; }

    public byte TipoAssinatura { get; set; }

    public virtual ICollection<Assinante> Assinantes { get; set; } = new List<Assinante>();

    public virtual ICollection<Bloqueio> BloqueioIdBloqueadoNavigations { get; set; } = new List<Bloqueio>();

    public virtual ICollection<Bloqueio> BloqueioIdBloqueadorNavigations { get; set; } = new List<Bloqueio>();

    public virtual ICollection<Colecao> Colecaos { get; set; } = new List<Colecao>();

    public virtual ICollection<Comentario> Comentarios { get; set; } = new List<Comentario>();

    public virtual ICollection<ConquistaProgresso> ConquistaProgressos { get; set; } = new List<ConquistaProgresso>();

    public virtual ICollection<Denuncium> DenunciumIdDenunciadoNavigations { get; set; } = new List<Denuncium>();

    public virtual ICollection<Denuncium> DenunciumIdDenuncianteNavigations { get; set; } = new List<Denuncium>();

    public virtual ICollection<Evento> Eventos { get; set; } = new List<Evento>();

    public virtual ICollection<HistoricoXp> HistoricoXps { get; set; } = new List<HistoricoXp>();

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;

    public virtual ICollection<LinkExterno> LinkExternos { get; set; } = new List<LinkExterno>();

    public virtual ICollection<ModeracaoFila> ModeracaoFilas { get; set; } = new List<ModeracaoFila>();

    public virtual ICollection<Notificacao> Notificacaos { get; set; } = new List<Notificacao>();

    public virtual ICollection<PerfilConquistum> PerfilConquista { get; set; } = new List<PerfilConquistum>();

    public virtual PerfilProgresso? PerfilProgresso { get; set; }

    public virtual ICollection<Publicacao> Publicacaos { get; set; } = new List<Publicacao>();

    public virtual ICollection<Relacionamento> RelacionamentoIdSeguidoNavigations { get; set; } = new List<Relacionamento>();

    public virtual ICollection<Relacionamento> RelacionamentoIdSeguidorNavigations { get; set; } = new List<Relacionamento>();

    public virtual ICollection<Silenciamento> SilenciamentoIdSilenciadoNavigations { get; set; } = new List<Silenciamento>();

    public virtual ICollection<Silenciamento> SilenciamentoIdSilenciadorNavigations { get; set; } = new List<Silenciamento>();
}
