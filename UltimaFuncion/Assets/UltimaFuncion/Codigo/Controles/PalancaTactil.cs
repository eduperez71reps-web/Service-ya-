using UnityEngine;
using UnityEngine.EventSystems;

namespace UltimaFuncion.Controles
{
    /// <summary>Palanca para moverse. Aparece donde se apoya el dedo, dentro de la mitad izquierda.</summary>
    [DisallowMultipleComponent]
    public sealed class PalancaTactil : MonoBehaviour,
        IPointerDownHandler, IPointerUpHandler, IInitializePotentialDragHandler, IDragHandler
    {
        private const int SinDedo = int.MinValue;

        [SerializeField] private RectTransform fondo;
        [SerializeField] private RectTransform perilla;
        [SerializeField, Min(10f)] private float radio = 130f;
        [SerializeField, Range(0f, 0.5f)] private float zonaMuerta = 0.12f;

        private RectTransform _area;
        private Vector2 _posicionDeDescanso;
        private int _dedo = SinDedo;

        /// <summary>Dirección de la palanca, de largo 0 a 1.</summary>
        public Vector2 Valor { get; private set; }

        private void Awake()
        {
            _area = (RectTransform)transform;
            _posicionDeDescanso = fondo.anchoredPosition;
        }

        private void OnDisable() => Soltar();

        public void OnPointerDown(PointerEventData datos)
        {
            if (_dedo != SinDedo)
            {
                return;
            }

            _dedo = datos.pointerId;
            if (Convertir(_area, datos, out Vector2 local))
            {
                // El fondo está anclado a la esquina inferior izquierda del área.
                fondo.anchoredPosition = local - _area.rect.min;
            }

            Actualizar(datos);
        }

        public void OnInitializePotentialDrag(PointerEventData datos) => datos.useDragThreshold = false;

        public void OnDrag(PointerEventData datos)
        {
            if (datos.pointerId == _dedo)
            {
                Actualizar(datos);
            }
        }

        public void OnPointerUp(PointerEventData datos)
        {
            if (datos.pointerId == _dedo)
            {
                Soltar();
            }
        }

        private void Actualizar(PointerEventData datos)
        {
            if (!Convertir(fondo, datos, out Vector2 local))
            {
                return;
            }

            Vector2 cruda = Vector2.ClampMagnitude((local - fondo.rect.center) / radio, 1f);
            perilla.anchoredPosition = cruda * radio;

            float largo = cruda.magnitude;
            Valor = largo <= zonaMuerta
                ? Vector2.zero
                : cruda / largo * Mathf.InverseLerp(zonaMuerta, 1f, largo);
        }

        private void Soltar()
        {
            _dedo = SinDedo;
            Valor = Vector2.zero;
            perilla.anchoredPosition = Vector2.zero;
            fondo.anchoredPosition = _posicionDeDescanso;
        }

        private static bool Convertir(RectTransform rect, PointerEventData datos, out Vector2 local) =>
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, datos.position, datos.pressEventCamera, out local);
    }
}
