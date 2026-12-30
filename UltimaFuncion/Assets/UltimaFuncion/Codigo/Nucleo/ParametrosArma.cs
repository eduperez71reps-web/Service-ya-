using System;

namespace UltimaFuncion.Nucleo
{
    /// <summary>Números que necesita <see cref="EstadoArma"/> para funcionar.</summary>
    public readonly struct ParametrosArma
    {
        public ParametrosArma(int capacidadCargador, int reservaInicial, float disparosPorSegundo, float segundosRecarga)
        {
            if (capacidadCargador <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(capacidadCargador));
            }

            if (reservaInicial < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(reservaInicial));
            }

            if (!(disparosPorSegundo > 0f))
            {
                throw new ArgumentOutOfRangeException(nameof(disparosPorSegundo));
            }

            if (!(segundosRecarga >= 0f))
            {
                throw new ArgumentOutOfRangeException(nameof(segundosRecarga));
            }

            CapacidadCargador = capacidadCargador;
            ReservaInicial = reservaInicial;
            SegundosEntreDisparos = 1f / disparosPorSegundo;
            SegundosRecarga = segundosRecarga;
        }

        public int CapacidadCargador { get; }
        public int ReservaInicial { get; }
        public float SegundosEntreDisparos { get; }
        public float SegundosRecarga { get; }
    }
}
