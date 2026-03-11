using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class Notificacao
{
    public Guid IdNotificacao { get; set; }

    public Guid IdPerfilDestino { get; set; }

    public Guid? IdEvento { get; set; }

    public Guid? IdPublicacao { get; set; }

    public int? IdConquista { get; set; }

    public string Mensagem { get; set; } = null!;

    public bool? Lida { get; set; }

    public DateTime? DataNotificacao { get; set; }

    public DateTime? DataLeitura { get; set; }

    public virtual Conquistum? IdConquistaNavigation { get; set; }

    public virtual Evento? IdEventoNavigation { get; set; }

    public virtual Perfil IdPerfilDestinoNavigation { get; set; } = null!;

    public virtual Publicacao? IdPublicacaoNavigation { get; set; }
}
