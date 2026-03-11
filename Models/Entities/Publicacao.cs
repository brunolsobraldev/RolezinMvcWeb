using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class Publicacao
{
    public Guid IdPublicacao { get; set; }

    public Guid IdPerfil { get; set; }

    public DateTime? DataPublicacao { get; set; }

    public int QuantidadeCurtidas { get; set; }

    public byte StatusPublicacao { get; set; }

    public bool Privada { get; set; }

    public virtual ICollection<Comentario> Comentarios { get; set; } = new List<Comentario>();

    public virtual ICollection<Denuncium> Denuncia { get; set; } = new List<Denuncium>();

    public virtual ICollection<HistoricoXp> HistoricoXps { get; set; } = new List<HistoricoXp>();

    public virtual Perfil IdPerfilNavigation { get; set; } = null!;

    public virtual ICollection<Midium> Midia { get; set; } = new List<Midium>();

    public virtual ICollection<ModeracaoFila> ModeracaoFilas { get; set; } = new List<ModeracaoFila>();

    public virtual ICollection<Notificacao> Notificacaos { get; set; } = new List<Notificacao>();

    public virtual ICollection<PublicacaoHashtag> PublicacaoHashtags { get; set; } = new List<PublicacaoHashtag>();

    public virtual RolePublicacao? RolePublicacao { get; set; }
}
