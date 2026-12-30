using System;

namespace UltimaFuncion.Nucleo
{
    /// <summary>
    /// Vida de cualquier cosa que pueda recibir daño (jugador, bots, blancos).
    /// Es lógica pura: no depende de Unity, así se puede probar sola y usar en un servidor más adelante.
    /// </summary>
    public sealed class Vitalidad
    {
        public Vitalidad(float maxima)
        {
            if (!(maxima > 0f))
            {
                throw new ArgumentOutOfRangeException(nameof(maxima), "La vida máxima tiene que ser mayor que cero.");
            }

            Maxima = maxima;
            Actual = maxima;
        }

        public float Maxima { get; }
        public float Actual { get; private set; }
        public float Fraccion => Actual / Maxima;
        public bool EstaVivo => Actual > 0f;

        /// <summary>Se dispara cada vez que cambia la vida actual.</summary>
        public event Action<Vitalidad> Cambio;

        /// <summary>Se dispara una sola vez, cuando la vida llega a cero.</summary>
        public event Action<Vitalidad> Agotada;

        /// <summary>Resta vida y devuelve cuánto daño se aplicó de verdad.</summary>
        public float RecibirDanio(float cantidad)
        {
            if (!EstaVivo || !(cantidad > 0f))
            {
                return 0f;
            }

            float aplicado = Math.Min(cantidad, Actual);
            Actual -= aplicado;
            Cambio?.Invoke(this);

            if (!EstaVivo)
            {
                Agotada?.Invoke(this);
            }

            return aplicado;
        }

        /// <summary>Vuelve a la vida completa.</summary>
        public void Restaurar()
        {
            Actual = Maxima;
            Cambio?.Invoke(this);
        }
    }
}
