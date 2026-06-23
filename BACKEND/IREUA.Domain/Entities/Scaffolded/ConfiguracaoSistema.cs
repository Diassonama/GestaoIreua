using System;
using System.Collections.Generic;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class ConfiguracaoSistema
{
    public int Id { get; private set; }

    public int AnoExercicio { get; private set; }

    public int RegistosPorPagina { get; private set; }

    public string TipoReciboPadrao { get; private set; } = null!;

    public decimal ValorCotaMensalPadrao { get; private set; }

    public int DiaVencimentoCota { get; private set; }

    public DateTime DataUltimaModificacao { get; private set; }

    private ConfiguracaoSistema()
    {
    }

    public ConfiguracaoSistema(
        int anoExercicio,
        int registosPorPagina,
        string tipoReciboPadrao,
        decimal valorCotaMensalPadrao,
        int diaVencimentoCota)
    {
        Validar(anoExercicio, registosPorPagina, tipoReciboPadrao, valorCotaMensalPadrao, diaVencimentoCota);

        AnoExercicio = anoExercicio;
        RegistosPorPagina = registosPorPagina;
        TipoReciboPadrao = tipoReciboPadrao.Trim().ToUpperInvariant();
        ValorCotaMensalPadrao = valorCotaMensalPadrao;
        DiaVencimentoCota = diaVencimentoCota;
        DataUltimaModificacao = DateTime.UtcNow;
    }

    public void Atualizar(
        int anoExercicio,
        int registosPorPagina,
        string tipoReciboPadrao,
        decimal valorCotaMensalPadrao,
        int diaVencimentoCota)
    {
        Validar(anoExercicio, registosPorPagina, tipoReciboPadrao, valorCotaMensalPadrao, diaVencimentoCota);

        AnoExercicio = anoExercicio;
        RegistosPorPagina = registosPorPagina;
        TipoReciboPadrao = tipoReciboPadrao.Trim().ToUpperInvariant();
        ValorCotaMensalPadrao = valorCotaMensalPadrao;
        DiaVencimentoCota = diaVencimentoCota;
        DataUltimaModificacao = DateTime.UtcNow;
    }

    private static void Validar(
        int anoExercicio,
        int registosPorPagina,
        string tipoReciboPadrao,
        decimal valorCotaMensalPadrao,
        int diaVencimentoCota)
    {
        if (anoExercicio < 1900)
        {
            throw new ArgumentOutOfRangeException(nameof(anoExercicio));
        }

        if (registosPorPagina <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(registosPorPagina));
        }

        if (string.IsNullOrWhiteSpace(tipoReciboPadrao))
        {
            throw new ArgumentException("O tipo de recibo padrao e obrigatorio.", nameof(tipoReciboPadrao));
        }

        if (valorCotaMensalPadrao < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(valorCotaMensalPadrao));
        }

        if (diaVencimentoCota < 1 || diaVencimentoCota > 31)
        {
            throw new ArgumentOutOfRangeException(nameof(diaVencimentoCota));
        }
    }
}
