using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class Usuario
{
    public Guid IdUsuario { get; set; }

    public string Nickname { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string HashSenha { get; set; } = null!;

    public bool Verificado { get; set; }

    public byte StatusUsuario { get; set; }

    public DateTime DataCriacao { get; set; }

    public virtual Documento? Documento { get; set; }

    public virtual ICollection<EstabelecimentoDono> EstabelecimentoDonos { get; set; } = new List<EstabelecimentoDono>();

    public virtual ICollection<LoginUsuario> LoginUsuarios { get; set; } = new List<LoginUsuario>();

    public virtual ICollection<ModeracaoFila> ModeracaoFilas { get; set; } = new List<ModeracaoFila>();

    public virtual Perfil? Perfil { get; set; }

    public virtual ICollection<Telefone> Telefones { get; set; } = new List<Telefone>();

    public virtual ICollection<TermoAceiteUsuario> TermoAceiteUsuarios { get; set; } = new List<TermoAceiteUsuario>();

    public virtual ICollection<UsuarioPapel> UsuarioPapels { get; set; } = new List<UsuarioPapel>();
}
