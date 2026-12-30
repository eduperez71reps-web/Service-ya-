using UnityEngine;

namespace UltimaFuncion.Juego
{
    /// <summary>Rayos de física que ignoran al propio personaje y no generan basura en memoria.</summary>
    public static class Rayos
    {
        private static readonly RaycastHit[] Impactos = new RaycastHit[24];

        /// <summary>Primer impacto de un rayo, salteando los colliders que cuelgan de <paramref name="ignorar"/>.</summary>
        public static bool Lanzar(Vector3 origen, Vector3 direccion, float distancia, Transform ignorar, out RaycastHit impacto)
        {
            int cantidad = Physics.RaycastNonAlloc(
                origen, direccion, Impactos, distancia, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            return MasCercano(cantidad, ignorar, out impacto);
        }

        /// <summary>Igual que <see cref="Lanzar"/>, pero con una esfera. Sirve para que la cámara no atraviese paredes.</summary>
        public static bool LanzarEsfera(Vector3 origen, float radio, Vector3 direccion, float distancia, Transform ignorar, out RaycastHit impacto)
        {
            int cantidad = Physics.SphereCastNonAlloc(
                origen, radio, direccion, Impactos, distancia, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            return MasCercano(cantidad, ignorar, out impacto);
        }

        private static bool MasCercano(int cantidad, Transform ignorar, out RaycastHit impacto)
        {
            int mejor = -1;
            for (int i = 0; i < cantidad; i++)
            {
                if (ignorar != null && Impactos[i].transform.IsChildOf(ignorar))
                {
                    continue;
                }

                if (mejor < 0 || Impactos[i].distance < Impactos[mejor].distance)
                {
                    mejor = i;
                }
            }

            impacto = mejor >= 0 ? Impactos[mejor] : default;
            return mejor >= 0;
        }
    }
}
