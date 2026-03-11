using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class RoleItem
{
    public Guid IdRoleItem { get; set; }

    public Guid IdRolePublicacao { get; set; }

    public Guid? IdEstabelecimento { get; set; }

    public Guid? IdEvento { get; set; }

    public string Titulo { get; set; } = null!;

    public string Descricao { get; set; } = null!;

    public int Ordenacao { get; set; }

    public decimal Avaliacao { get; set; }

    public DateTime? DataVisita { get; set; }

    public byte StatusRoleItem { get; set; }

    public virtual Estabelecimento? IdEstabelecimentoNavigation { get; set; }

    public virtual Evento? IdEventoNavigation { get; set; }

    public virtual RolePublicacao IdRolePublicacaoNavigation { get; set; } = null!;

    public virtual ICollection<Midium> Midia { get; set; } = new List<Midium>();

    public virtual RoleItemDetalhe? RoleItemDetalhe { get; set; }
}
