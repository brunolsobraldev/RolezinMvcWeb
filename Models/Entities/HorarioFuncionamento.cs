using System;
using System.Collections.Generic;

namespace RolezinWebMvc.Models.Entities;

public partial class HorarioFuncionamento
{
    public Guid IdHorario { get; set; }

    public Guid IdEstabelecimento { get; set; }

    public byte DiaSemana { get; set; }

    public TimeOnly HoraAbertura { get; set; }

    public TimeOnly HoraFechamento { get; set; }

    public virtual Estabelecimento IdEstabelecimentoNavigation { get; set; } = null!;
}
