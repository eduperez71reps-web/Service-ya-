using UltimaFuncion.Nucleo;
using UnityEngine;

namespace UltimaFuncion.Juego
{
    /// <summary>Le da vida a un objeto de la escena.</summary>
    [DisallowMultipleComponent]
    public sealed class Daniable : MonoBehaviour, IDaniable
    {
        [SerializeField, Min(1f)] private float vidaMaxima = 100f;

        private Vitalidad _vitalidad;

        // Se crea al primer uso para no depender del orden en que Unity despierta los objetos.
        public Vitalidad Vitalidad => _vitalidad ??= new Vitalidad(vidaMaxima);

        public float RecibirDanio(in InfoDanio info) => Vitalidad.RecibirDanio(info.Cantidad);
    }
}
