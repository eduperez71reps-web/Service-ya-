using UnityEngine;

namespace UltimaFuncion.Controles
{
    /// <summary>Junta la palanca, la zona de mirada y los botones, y los muestra u oculta.</summary>
    [DisallowMultipleComponent]
    public sealed class ControlesTactiles : MonoBehaviour
    {
        [SerializeField, Tooltip("Objeto que contiene todos los controles.")]
        private GameObject panel;
        [SerializeField] private PalancaTactil palanca;
        [SerializeField] private ZonaDeMirada zonaDeMirada;
        [SerializeField, Tooltip("La que está sobre el botón de disparo.")]
        private ZonaDeMirada miradaDelDisparo;
        [SerializeField] private BotonTactil botonDisparar;
        [SerializeField] private BotonTactil botonApuntar;
        [SerializeField] private BotonTactil botonRecargar;
        [SerializeField] private BotonTactil botonSaltar;

        public bool Visibles => panel.activeSelf;
        public Vector2 Mover => palanca.Valor;
        public bool Disparar => botonDisparar.Activo;
        public bool Apuntar => botonApuntar.Activo;

        public Vector2 ConsumirMirada() => zonaDeMirada.Consumir() + miradaDelDisparo.Consumir();

        public bool ConsumirRecarga() => botonRecargar.ConsumirToque();

        public bool ConsumirSalto() => botonSaltar.ConsumirToque();

        public void Mostrar(bool visibles)
        {
            if (panel.activeSelf != visibles)
            {
                panel.SetActive(visibles);
            }
        }
    }
}
