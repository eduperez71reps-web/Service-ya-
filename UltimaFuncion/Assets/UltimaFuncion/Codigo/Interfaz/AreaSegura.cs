using UnityEngine;

namespace UltimaFuncion.Interfaz
{
    /// <summary>Acomoda la interfaz para que no quede debajo de la cámara o los bordes redondeados del celular.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public sealed class AreaSegura : MonoBehaviour
    {
        private RectTransform _rect;
        private Rect _areaAplicada;
        private Vector2Int _pantallaAplicada;

        private void Awake()
        {
            _rect = (RectTransform)transform;
            Aplicar();
        }

        private void Update()
        {
            if (Screen.safeArea != _areaAplicada
                || Screen.width != _pantallaAplicada.x
                || Screen.height != _pantallaAplicada.y)
            {
                Aplicar();
            }
        }

        private void Aplicar()
        {
            _areaAplicada = Screen.safeArea;
            _pantallaAplicada = new Vector2Int(Screen.width, Screen.height);
            if (_pantallaAplicada.x <= 0 || _pantallaAplicada.y <= 0)
            {
                return;
            }

            Vector2 pantalla = _pantallaAplicada;
            _rect.anchorMin = _areaAplicada.min / pantalla;
            _rect.anchorMax = _areaAplicada.max / pantalla;
            _rect.offsetMin = Vector2.zero;
            _rect.offsetMax = Vector2.zero;
        }
    }
}
