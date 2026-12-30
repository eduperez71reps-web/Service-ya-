using UnityEngine;
using UnityEngine.EventSystems;

namespace UltimaFuncion.Controles
{
    /// <summary>Gira la cámara al arrastrar el dedo. También va en el botón de disparo, para apuntar mientras se dispara.</summary>
    [DisallowMultipleComponent]
    public sealed class ZonaDeMirada : MonoBehaviour, IInitializePotentialDragHandler, IDragHandler
    {
        private Vector2 _acumulado;

        /// <summary>Devuelve lo arrastrado desde la última consulta, en alturas de pantalla, y lo pone en cero.</summary>
        public Vector2 Consumir()
        {
            Vector2 total = _acumulado;
            _acumulado = Vector2.zero;
            return total;
        }

        private void OnDisable() => _acumulado = Vector2.zero;

        public void OnInitializePotentialDrag(PointerEventData datos) => datos.useDragThreshold = false;

        public void OnDrag(PointerEventData datos)
        {
            // Se divide por el alto para que gire igual en cualquier resolución.
            _acumulado += datos.delta / Mathf.Max(1, Screen.height);
        }
    }
}
