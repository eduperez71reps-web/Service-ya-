using UltimaFuncion.Nucleo;
using UnityEngine;

namespace UltimaFuncion.Juego
{
    /// <summary>Valores de un arma. Se editan desde el Inspector, sin tocar código.</summary>
    [CreateAssetMenu(menuName = "Ultima Funcion/Arma", fileName = "Arma")]
    public sealed class DatosArma : ScriptableObject
    {
        [SerializeField] private string nombre = "Arma";

        [Header("Disparo")]
        [SerializeField, Min(0f)] private float danio = 20f;
        [SerializeField, Min(0.1f)] private float disparosPorSegundo = 4f;
        [SerializeField, Min(1f)] private float alcance = 80f;

        [Header("Dispersión en grados (menos = más precisa)")]
        [SerializeField, Range(0f, 20f)] private float dispersionNormal = 1.5f;
        [SerializeField, Range(0f, 20f)] private float dispersionApuntando = 0.3f;

        [Header("Munición")]
        [SerializeField, Min(1)] private int capacidadCargador = 12;
        [SerializeField, Min(0)] private int reservaInicial = 60;
        [SerializeField, Min(0f)] private float segundosRecarga = 1.4f;

        public string Nombre => nombre;
        public float Danio => danio;
        public float Alcance => alcance;

        public float Dispersion(bool apuntando) => apuntando ? dispersionApuntando : dispersionNormal;

        public ParametrosArma CrearParametros() =>
            new ParametrosArma(capacidadCargador, reservaInicial, disparosPorSegundo, segundosRecarga);
    }
}
