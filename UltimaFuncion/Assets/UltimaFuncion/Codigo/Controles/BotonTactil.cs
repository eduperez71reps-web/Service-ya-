using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UltimaFuncion.Controles
{
    /// <summary>Botón de acción. Se puede mantener apretado, tocar una vez o usar como llave (encendido/apagado).</summary>
    [DisallowMultipleComponent]
    public sealed class BotonTactil : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        private const int SinDedo = int.MinValue;

        [SerializeField] private Image imagen;
        [SerializeField] private Color colorNormal = new Color(1f, 1f, 1f, 0.35f);
        [SerializeField] private Color colorActivo = new Color(1f, 0.8f, 0.3f, 0.8f);
        [SerializeField, Tooltip("Cada toque lo enciende o lo apaga.")]
        private bool esLlave;

        private int _dedo = SinDedo;
        private bool _encendido;
        private bool _tocado;

        /// <summary>Verdadero mientras está apretado o, si es llave, mientras está encendido.</summary>
        public bool Activo => esLlave ? _encendido : _dedo != SinDedo;

        /// <summary>Verdadero una sola vez por toque.</summary>
        public bool ConsumirToque()
        {
            bool tocado = _tocado;
            _tocado = false;
            return tocado;
        }

        private void OnEnable() => Pintar();

        private void OnDisable()
        {
            _dedo = SinDedo;
            _encendido = false;
            _tocado = false;
        }

        public void OnPointerDown(PointerEventData datos)
        {
            if (_dedo != SinDedo)
            {
                return;
            }

            _dedo = datos.pointerId;
            _tocado = true;
            if (esLlave)
            {
                _encendido = !_encendido;
            }

            Pintar();
        }

        public void OnPointerUp(PointerEventData datos)
        {
            if (datos.pointerId != _dedo)
            {
                return;
            }

            _dedo = SinDedo;
            Pintar();
        }

        private void Pintar()
        {
            imagen.color = Activo ? colorActivo : colorNormal;
        }
    }
}
