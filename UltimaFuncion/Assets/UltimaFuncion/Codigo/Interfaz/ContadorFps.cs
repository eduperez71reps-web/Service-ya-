using UnityEngine;
using UnityEngine.UI;

namespace UltimaFuncion.Interfaz
{
    /// <summary>Muestra los cuadros por segundo, para controlar el objetivo de 30 FPS.</summary>
    [DisallowMultipleComponent]
    public sealed class ContadorFps : MonoBehaviour
    {
        private const float SegundosEntreLecturas = 0.5f;

        [SerializeField] private Text texto;

        private int _cuadros;
        private float _tiempo;

        private void Update()
        {
            _cuadros++;
            _tiempo += Time.unscaledDeltaTime;
            if (_tiempo < SegundosEntreLecturas)
            {
                return;
            }

            texto.text = $"{Mathf.RoundToInt(_cuadros / _tiempo)} FPS";
            _cuadros = 0;
            _tiempo = 0f;
        }
    }
}
