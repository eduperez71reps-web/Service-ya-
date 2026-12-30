using System;
using UltimaFuncion.Nucleo;
using UnityEngine;

namespace UltimaFuncion.Juego
{
    /// <summary>Resultado de un tiro. Lo usan los efectos y la interfaz.</summary>
    public readonly struct InfoDisparo
    {
        public InfoDisparo(Vector3 boca, Vector3 destino, bool chocoConAlgo, bool hizoDanio)
        {
            Boca = boca;
            Destino = destino;
            ChocoConAlgo = chocoConAlgo;
            HizoDanio = hizoDanio;
        }

        public Vector3 Boca { get; }
        public Vector3 Destino { get; }
        public bool ChocoConAlgo { get; }
        public bool HizoDanio { get; }
    }

    /// <summary>Apunta, dispara y recarga el arma del personaje.</summary>
    [DisallowMultipleComponent]
    public sealed class TiradorPersonaje : MonoBehaviour
    {
        // Si el punto de mira está pegado al personaje, la dirección se calcula con los ángulos.
        private const float DistanciaMinimaDeMira = 0.75f;

        [SerializeField] private DatosArma arma;
        [SerializeField, Tooltip("Desde acá salen los tiros de verdad (altura de los ojos).")]
        private Transform ojos;
        [SerializeField, Tooltip("Se inclina hacia arriba y abajo con la mira.")]
        private Transform pivoteArma;
        [SerializeField, Tooltip("Desde acá salen los efectos.")]
        private Transform boca;

        private EstadoArma _estado;

        public DatosArma Arma => arma;
        public EstadoArma Estado => _estado ??= new EstadoArma(arma.CrearParametros());

        public event Action<InfoDisparo> Disparo;

        public void Actualizar(in OrdenesPersonaje ordenes, float segundos)
        {
            pivoteArma.localRotation = Quaternion.Euler(ordenes.Pitch, 0f, 0f);
            Estado.Avanzar(segundos);

            if (ordenes.Recargar)
            {
                Estado.IntentarRecargar();
            }

            if (!ordenes.Disparar)
            {
                return;
            }

            if (Estado.IntentarDisparar())
            {
                Disparar(ordenes);
            }
            else if (Estado.CargadorVacio)
            {
                Estado.IntentarRecargar();
            }
        }

        private void Disparar(in OrdenesPersonaje ordenes)
        {
            Vector3 origen = ojos.position;
            Vector3 direccion = CalcularDireccion(ordenes, origen);

            bool choco = Rayos.Lanzar(origen, direccion, arma.Alcance, transform, out RaycastHit impacto);
            Vector3 destino = choco ? impacto.point : origen + direccion * arma.Alcance;
            bool hizoDanio = false;

            if (choco)
            {
                IDaniable victima = impacto.collider.GetComponentInParent<IDaniable>();
                hizoDanio = victima != null
                    && victima.RecibirDanio(new InfoDanio(arma.Danio, impacto.point, gameObject)) > 0f;
            }

            Disparo?.Invoke(new InfoDisparo(boca.position, destino, choco, hizoDanio));
        }

        private Vector3 CalcularDireccion(in OrdenesPersonaje ordenes, Vector3 origen)
        {
            Vector3 hastaLaMira = ordenes.PuntoDeMira - origen;
            Quaternion mira = hastaLaMira.sqrMagnitude > DistanciaMinimaDeMira * DistanciaMinimaDeMira
                ? Quaternion.LookRotation(hastaLaMira)
                : Quaternion.Euler(ordenes.Pitch, ordenes.Yaw, 0f);

            Vector2 desvio = UnityEngine.Random.insideUnitCircle * arma.Dispersion(ordenes.Apuntar);
            return mira * Quaternion.Euler(desvio.y, desvio.x, 0f) * Vector3.forward;
        }
    }
}
