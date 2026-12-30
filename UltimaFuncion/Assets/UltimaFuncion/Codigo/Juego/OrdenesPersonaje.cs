using UnityEngine;

namespace UltimaFuncion.Juego
{
    /// <summary>
    /// Lo que un personaje quiere hacer en este cuadro.
    /// El jugador, los bots y (más adelante) la red producen lo mismo, así el personaje no sabe quién lo maneja.
    /// </summary>
    public struct OrdenesPersonaje
    {
        /// <summary>X = costado, Y = adelante. Relativo a hacia dónde mira el personaje.</summary>
        public Vector2 Mover;

        /// <summary>Giro horizontal en grados, absoluto en el mundo.</summary>
        public float Yaw;

        /// <summary>Inclinación en grados. Positivo = mirar hacia abajo.</summary>
        public float Pitch;

        /// <summary>Punto del mundo al que se quiere acertar.</summary>
        public Vector3 PuntoDeMira;

        public bool Correr;
        public bool Saltar;
        public bool Apuntar;
        public bool Disparar;
        public bool Recargar;
    }

    /// <summary>Algo que decide qué hace un personaje: jugador local, bot o red.</summary>
    public interface IFuenteDeOrdenes
    {
        OrdenesPersonaje LeerOrdenes(float segundos);
    }
}
