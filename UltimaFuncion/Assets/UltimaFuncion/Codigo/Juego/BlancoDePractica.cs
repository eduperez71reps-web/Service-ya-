using UltimaFuncion.Nucleo;
using UnityEngine;

namespace UltimaFuncion.Juego
{
    /// <summary>Blanco de feria: destella al recibir un tiro, se cae sin vida y se vuelve a levantar.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Daniable))]
    public sealed class BlancoDePractica : MonoBehaviour
    {
        private const float AnguloCaido = 85f;
        private const float GradosPorSegundo = 360f;
        private const float SegundosDestello = 0.08f;

        [SerializeField, Tooltip("Parte que se cae hacia atrás.")]
        private Transform articulacion;
        [SerializeField, Tooltip("Parte que cambia de color al recibir un tiro.")]
        private Renderer disco;
        [SerializeField] private Material materialNormal;
        [SerializeField] private Material materialDestello;
        [SerializeField, Min(0f)] private float segundosCaido = 3f;

        private Vitalidad _vitalidad;
        private float _angulo;
        private float _restoCaido;
        private float _restoDestello;
        private float _vidaAnterior;

        private void Awake()
        {
            _vitalidad = GetComponent<Daniable>().Vitalidad;
            _vidaAnterior = _vitalidad.Actual;
        }

        private void OnEnable()
        {
            _vitalidad.Cambio += AlCambiarVida;
            _vitalidad.Agotada += AlQuedarSinVida;
        }

        private void OnDisable()
        {
            _vitalidad.Cambio -= AlCambiarVida;
            _vitalidad.Agotada -= AlQuedarSinVida;
        }

        private void Update()
        {
            float segundos = Time.deltaTime;

            if (_restoDestello > 0f)
            {
                _restoDestello -= segundos;
                if (_restoDestello <= 0f)
                {
                    disco.sharedMaterial = materialNormal;
                }
            }

            if (!_vitalidad.EstaVivo)
            {
                _restoCaido -= segundos;
                if (_restoCaido <= 0f)
                {
                    _vitalidad.Restaurar();
                }
            }

            float destino = _vitalidad.EstaVivo ? 0f : AnguloCaido;
            if (!Mathf.Approximately(_angulo, destino))
            {
                _angulo = Mathf.MoveTowards(_angulo, destino, GradosPorSegundo * segundos);
                articulacion.localRotation = Quaternion.Euler(_angulo, 0f, 0f);
            }
        }

        private void AlCambiarVida(Vitalidad vitalidad)
        {
            if (vitalidad.Actual < _vidaAnterior)
            {
                disco.sharedMaterial = materialDestello;
                _restoDestello = SegundosDestello;
            }

            _vidaAnterior = vitalidad.Actual;
        }

        private void AlQuedarSinVida(Vitalidad vitalidad)
        {
            _restoCaido = segundosCaido;
        }
    }
}
