using UnityEngine;

namespace UltimaFuncion.Juego
{
    /// <summary>Cómo se mueve un personaje. Lo comparten el jugador y los bots, para que nadie tenga ventaja.</summary>
    [CreateAssetMenu(menuName = "Ultima Funcion/Personaje", fileName = "Personaje")]
    public sealed class DatosPersonaje : ScriptableObject
    {
        [Header("Velocidades (metros por segundo)")]
        [SerializeField, Min(0f)] private float velocidadCaminar = 4f;
        [SerializeField, Min(0f)] private float velocidadCorrer = 6.5f;
        [SerializeField, Min(0f)] private float velocidadApuntando = 2.5f;
        [SerializeField, Min(0.1f)] private float aceleracion = 35f;

        [Header("Salto")]
        [SerializeField, Min(0f)] private float alturaSalto = 1.1f;
        [SerializeField, Min(0.1f)] private float gravedad = 22f;

        public float VelocidadCaminar => velocidadCaminar;
        public float VelocidadCorrer => velocidadCorrer;
        public float VelocidadApuntando => velocidadApuntando;
        public float Aceleracion => aceleracion;
        public float Gravedad => gravedad;
        public float ImpulsoSalto => Mathf.Sqrt(2f * gravedad * alturaSalto);
    }
}
