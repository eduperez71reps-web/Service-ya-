using UltimaFuncion.Juego;
using UnityEngine;

namespace UltimaFuncion.Controles
{
    /// <summary>Cámara sobre el hombro derecho. Se acerca al apuntar y no atraviesa paredes.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Camera))]
    public sealed class CamaraTerceraPersona : MonoBehaviour
    {
        private const float RadioChoque = 0.2f;
        private const float DistanciaMinima = 0.3f;

        [SerializeField] private JugadorLocal jugador;

        [Header("Posición respecto de la cabeza")]
        [SerializeField, Min(0f)] private float alturaCabeza = 1.6f;
        [SerializeField] private Vector3 desvioNormal = new Vector3(0.65f, 0.25f, -3.4f);
        [SerializeField] private Vector3 desvioApuntando = new Vector3(0.6f, 0.1f, -1.7f);

        [Header("Zoom")]
        [SerializeField, Range(20f, 90f)] private float campoNormal = 60f;
        [SerializeField, Range(20f, 90f)] private float campoApuntando = 42f;
        [SerializeField, Min(0.1f)] private float velocidadZoom = 7f;
        [SerializeField, Min(0.1f)] private float velocidadAlejarse = 6f;

        private Camera _camara;
        private float _zoom;
        private float _distancia;

        private void Awake()
        {
            _camara = GetComponent<Camera>();
        }

        private void Start()
        {
            _distancia = desvioNormal.magnitude;
            Ubicar(0f);
        }

        private void LateUpdate() => Ubicar(Time.deltaTime);

        /// <summary>Punto del mundo que está debajo de la cruz de la pantalla.</summary>
        public Vector3 CalcularPuntoDeMira(float alcance)
        {
            Vector3 adelante = transform.forward;
            Vector3 cabeza = jugador.transform.position + Vector3.up * alturaCabeza;

            // El rayo empieza a la altura del jugador para no chocar con lo que haya entre él y la cámara.
            float hastaLaCabeza = Mathf.Max(0f, Vector3.Dot(cabeza - transform.position, adelante));
            Vector3 origen = transform.position + adelante * hastaLaCabeza;

            return Rayos.Lanzar(origen, adelante, alcance, jugador.transform, out RaycastHit impacto)
                ? impacto.point
                : origen + adelante * alcance;
        }

        private void Ubicar(float segundos)
        {
            _zoom = Mathf.MoveTowards(_zoom, jugador.Apuntando ? 1f : 0f, velocidadZoom * segundos);
            float suave = Mathf.SmoothStep(0f, 1f, _zoom);

            Quaternion giro = Quaternion.Euler(jugador.Pitch, jugador.Yaw, 0f);
            Vector3 cabeza = jugador.transform.position + Vector3.up * alturaCabeza;
            Vector3 desvio = giro * Vector3.Lerp(desvioNormal, desvioApuntando, suave);

            transform.SetPositionAndRotation(cabeza + desvio.normalized * CalcularDistancia(cabeza, desvio, segundos), giro);
            _camara.fieldOfView = Mathf.Lerp(campoNormal, campoApuntando, suave);
        }

        private float CalcularDistancia(Vector3 cabeza, Vector3 desvio, float segundos)
        {
            float deseada = desvio.magnitude;
            float permitida = deseada;
            if (Rayos.LanzarEsfera(cabeza, RadioChoque, desvio / deseada, deseada, jugador.transform, out RaycastHit choque))
            {
                permitida = Mathf.Max(DistanciaMinima, choque.distance);
            }

            // Si hay una pared se acerca de golpe; cuando se libera, se aleja de a poco.
            _distancia = permitida < _distancia
                ? permitida
                : Mathf.MoveTowards(_distancia, permitida, velocidadAlejarse * segundos);
            return _distancia;
        }
    }
}
