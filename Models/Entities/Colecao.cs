using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class Colecao
{
    public Guid IdColecao { get; set; }

    public Guid IdPerfil { get; set; }

    public string NomeColecao { get; set; } = null!;

    public string? DescricaoColecao { get; set; }

    public bool Visualizacao { get; set; }

    public DateTime? DataCriacao { get; set; }

    public byte StatusColecao { get; set; }

    public virtual Perfil IdPerfilNavigation { get; set; } = null!;
}
