using UnityEngine;

namespace UltimaFuncion.Juego
{
    /// <summary>Datos de un golpe recibido.</summary>
    public readonly struct InfoDanio
    {
        public InfoDanio(float cantidad, Vector3 punto, GameObject autor)
        {
            Cantidad = cantidad;
            Punto = punto;
            Autor = autor;
        }

        public float Cantidad { get; }
        public Vector3 Punto { get; }
        public GameObject Autor { get; }
    }

    /// <summary>Cualquier cosa a la que se le puede hacer daño.</summary>
    public interface IDaniable
    {
        /// <summary>Aplica el golpe y devuelve cuánta vida sacó de verdad.</summary>
        float RecibirDanio(in InfoDanio info);
    }
}
