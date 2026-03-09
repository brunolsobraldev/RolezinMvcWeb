using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class Assinante
{
    public Guid IdAssinante { get; set; }

    public int IdPlano { get; set; }

    public Guid? IdPerfil { get; set; }

    public Guid? IdEstabelecimento { get; set; }

    public DateTime DataInicio { get; set; }

    public DateTime DataExpiracao { get; set; }

    public byte StatusAssinatura { get; set; }

    public virtual Estabelecimento? IdEstabelecimentoNavigation { get; set; }

    public virtual Perfil? IdPerfilNavigation { get; set; }

    public virtual Plano IdPlanoNavigation { get; set; } = null!;
}
