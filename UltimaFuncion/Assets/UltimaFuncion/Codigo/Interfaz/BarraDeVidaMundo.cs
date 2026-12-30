using UltimaFuncion.Juego;
using UltimaFuncion.Nucleo;
using UnityEngine;

namespace UltimaFuncion.Interfaz
{
    /// <summary>Barra de vida que flota sobre un objeto y siempre mira a la cámara.</summary>
    [DisallowMultipleComponent]
    public sealed class BarraDeVidaMundo : MonoBehaviour
    {
        [SerializeField] private Daniable daniable;
        [SerializeField, Tooltip("Se achica hacia la izquierda. Su ancho completo es escala X = 1.")]
        private Transform relleno;

        private Vitalidad _vitalidad;
        private Transform _camara;

        private void Awake()
        {
            _vitalidad = daniable.Vitalidad;
        }

        private void OnEnable()
        {
            _vitalidad.Cambio += Mostrar;
            Mostrar(_vitalidad);
        }

        private void OnDisable()
        {
            _vitalidad.Cambio -= Mostrar;
        }

        private void LateUpdate()
        {
            if (_camara == null)
            {
                Camera principal = Camera.main;
                if (principal == null)
                {
                    return;
                }

                _camara = principal.transform;
            }

            transform.rotation = _camara.rotation;
        }

        private void Mostrar(Vitalidad vitalidad)
        {
            relleno.localScale = new Vector3(vitalidad.Fraccion, 1f, 1f);
        }
    }
}
