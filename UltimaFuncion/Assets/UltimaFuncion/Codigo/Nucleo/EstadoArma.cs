using System;

namespace UltimaFuncion.Nucleo
{
    /// <summary>
    /// Munición, cadencia y recarga de un arma. Lógica pura, sin Unity.
    /// Uso por cuadro: primero <see cref="Avanzar"/>, después <see cref="IntentarDisparar"/> o <see cref="IntentarRecargar"/>.
    /// </summary>
    public sealed class EstadoArma
    {
        private readonly ParametrosArma _parametros;
        private float _esperaDisparo;
        private float _tiempoRecarga;

        public EstadoArma(ParametrosArma parametros)
        {
            _parametros = parametros;
            EnCargador = parametros.CapacidadCargador;
            EnReserva = parametros.ReservaInicial;
        }

        public int EnCargador { get; private set; }
        public int EnReserva { get; private set; }
        public bool Recargando { get; private set; }

        public bool CargadorVacio => EnCargador == 0;
        public bool CargadorLleno => EnCargador >= _parametros.CapacidadCargador;

        /// <summary>De 0 a 1 mientras recarga. 0 si no está recargando.</summary>
        public float ProgresoRecarga
        {
            get
            {
                if (!Recargando)
                {
                    return 0f;
                }

                return _parametros.SegundosRecarga <= 0f
                    ? 1f
                    : Math.Min(1f, _tiempoRecarga / _parametros.SegundosRecarga);
            }
        }

        /// <summary>Hace pasar el tiempo. Se llama una vez por cuadro.</summary>
        public void Avanzar(float segundos)
        {
            if (!(segundos > 0f))
            {
                return;
            }

            // Lo que sobra del cuadro en que termina la espera se descuenta de la siguiente,
            // para que la cadencia sea la misma a 30 o a 60 FPS. Si no se dispara en ese cuadro, se pierde.
            _esperaDisparo = _esperaDisparo > 0f ? _esperaDisparo - segundos : 0f;

            if (!Recargando)
            {
                return;
            }

            _tiempoRecarga += segundos;
            if (_tiempoRecarga >= _parametros.SegundosRecarga)
            {
                TerminarRecarga();
            }
        }

        /// <summary>Gasta una munición si se puede disparar ahora. Devuelve si salió el tiro.</summary>
        public bool IntentarDisparar()
        {
            if (Recargando || CargadorVacio || _esperaDisparo > 0f)
            {
                return false;
            }

            EnCargador--;
            _esperaDisparo += _parametros.SegundosEntreDisparos;
            return true;
        }

        /// <summary>Empieza a recargar si hace falta y hay reserva. Devuelve si empezó.</summary>
        public bool IntentarRecargar()
        {
            if (Recargando || CargadorLleno || EnReserva == 0)
            {
                return false;
            }

            Recargando = true;
            _tiempoRecarga = 0f;
            return true;
        }

        private void TerminarRecarga()
        {
            int faltan = _parametros.CapacidadCargador - EnCargador;
            int pasan = Math.Min(faltan, EnReserva);
            EnCargador += pasan;
            EnReserva -= pasan;
            Recargando = false;
            _tiempoRecarga = 0f;
        }
    }
}
