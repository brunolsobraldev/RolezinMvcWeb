using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class Comentario
{
    public Guid IdComentario { get; set; }

    public Guid IdPerfil { get; set; }

    public Guid IdPublicacao { get; set; }

    public Guid? IdComentarioPai { get; set; }

    public string Comentario1 { get; set; } = null!;

    public DateTime? DataComentario { get; set; }

    public byte StatusComentario { get; set; }

    public virtual ICollection<Denuncium> Denuncia { get; set; } = new List<Denuncium>();

    public virtual ICollection<HistoricoXp> HistoricoXps { get; set; } = new List<HistoricoXp>();

    public virtual Comentario? IdComentarioPaiNavigation { get; set; }

    public virtual Perfil IdPerfilNavigation { get; set; } = null!;

    public virtual Publicacao IdPublicacaoNavigation { get; set; } = null!;

    public virtual ICollection<Comentario> InverseIdComentarioPaiNavigation { get; set; } = new List<Comentario>();

    public virtual ICollection<ModeracaoFila> ModeracaoFilas { get; set; } = new List<ModeracaoFila>();
}
