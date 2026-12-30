using UnityEngine;
using UnityEngine.UI;

namespace UltimaFuncion.Controles
{
    /// <summary>Recibe toques sin dibujar nada, para no gastar GPU en una imagen transparente.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class ZonaInvisible : Graphic
    {
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
        }
    }
}
