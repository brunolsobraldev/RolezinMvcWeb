using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class Denuncium
{
    public Guid IdDenuncia { get; set; }

    public Guid IdDenunciante { get; set; }

    public Guid? IdDenunciado { get; set; }

    public Guid? IdPublicacao { get; set; }

    public Guid? IdEvento { get; set; }

    public Guid? IdComentario { get; set; }

    public string Motivo { get; set; } = null!;

    public string? DescricaoDenuncia { get; set; }

    public DateTime? DataDenuncia { get; set; }

    public byte StatusDenuncia { get; set; }

    public virtual Comentario? IdComentarioNavigation { get; set; }

    public virtual Perfil? IdDenunciadoNavigation { get; set; }

    public virtual Perfil IdDenuncianteNavigation { get; set; } = null!;

    public virtual Evento? IdEventoNavigation { get; set; }

    public virtual Publicacao? IdPublicacaoNavigation { get; set; }
}
