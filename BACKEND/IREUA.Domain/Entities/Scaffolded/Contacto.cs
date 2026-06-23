using System;
using System.Collections.Generic;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class Contacto
{
    public int Id { get; private set; }

    public int TipoContactoId { get; private set; }

    public string Valor { get; private set; } = null!;

    public string ResponsavelLider { get; private set; } = null!;

    public int? ComunidadeId { get; private set; }

    public int? EstruturaIgrejaId { get; private set; }

    public virtual Comunidade? Comunidade { get; private set; }

    public virtual EstruturasIgreja? EstruturaIgreja { get; private set; }

    public virtual TiposContacto TipoContacto { get; private set; } = null!;

    private Contacto()
    {
    }

    public Contacto(int tipoContactoId, string valor, string responsavelLider, int? comunidadeId = null, int? estruturaIgrejaId = null)
    {
        if (tipoContactoId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(tipoContactoId));
        }

        if (string.IsNullOrWhiteSpace(valor))
        {
            throw new ArgumentException("O valor do contacto e obrigatorio.", nameof(valor));
        }

        if (string.IsNullOrWhiteSpace(responsavelLider))
        {
            throw new ArgumentException("O responsavel do contacto e obrigatorio.", nameof(responsavelLider));
        }

        if (comunidadeId == 0)
        {
            comunidadeId = null;
        }

        if (comunidadeId is < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(comunidadeId));
        }

        if (estruturaIgrejaId == 0)
        {
            estruturaIgrejaId = null;
        }

        if (estruturaIgrejaId is < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(estruturaIgrejaId));
        }

        TipoContactoId = tipoContactoId;
        Valor = valor.Trim();
        ResponsavelLider = responsavelLider.Trim();
        ComunidadeId = comunidadeId;
        EstruturaIgrejaId = estruturaIgrejaId;
    }

    public void AlterarValor(string valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            throw new ArgumentException("O valor do contacto e obrigatorio.", nameof(valor));
        }

        Valor = valor.Trim();
    }

    public void AlterarResponsavel(string responsavelLider)
    {
        if (string.IsNullOrWhiteSpace(responsavelLider))
        {
            throw new ArgumentException("O responsavel do contacto e obrigatorio.", nameof(responsavelLider));
        }

        ResponsavelLider = responsavelLider.Trim();
    }
}
