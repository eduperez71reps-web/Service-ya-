using UltimaFuncion.Juego;
using UltimaFuncion.Nucleo;
using UnityEngine;
using UnityEngine.UI;

namespace UltimaFuncion.Interfaz
{
    /// <summary>Muestra munición, recarga y el aviso de acierto. Solo lee el estado del juego, nunca lo cambia.</summary>
    [DisallowMultipleComponent]
    public sealed class HudArma : MonoBehaviour
    {
        private const float SegundosAcierto = 0.12f;

        [SerializeField] private TiradorPersonaje tirador;
        [SerializeField] private Text textoNombre;
        [SerializeField] private Text textoMunicion;
        [SerializeField] private GameObject panelRecarga;
        [SerializeField, Tooltip("Barra que se estira de izquierda a derecha.")]
        private RectTransform barraRecarga;
        [SerializeField] private GameObject marcaAcierto;

        private int _cargadorMostrado = -1;
        private int _reservaMostrada = -1;
        private float _restoAcierto;

        private void OnEnable() => tirador.Disparo += AlDisparar;

        private void OnDisable() => tirador.Disparo -= AlDisparar;

        private void Start()
        {
            textoNombre.text = tirador.Arma.Nombre;
            panelRecarga.SetActive(false);
            marcaAcierto.SetActive(false);
        }

        private void LateUpdate()
        {
            EstadoArma estado = tirador.Estado;
            MostrarMunicion(estado);
            MostrarRecarga(estado);

            if (_restoAcierto > 0f)
            {
                _restoAcierto -= Time.deltaTime;
                if (_restoAcierto <= 0f)
                {
                    marcaAcierto.SetActive(false);
                }
            }
        }

        private void MostrarMunicion(EstadoArma estado)
        {
            // El texto se arma solo cuando cambia, para no generar basura en memoria en cada cuadro.
            if (estado.EnCargador == _cargadorMostrado && estado.EnReserva == _reservaMostrada)
            {
                return;
            }

            _cargadorMostrado = estado.EnCargador;
            _reservaMostrada = estado.EnReserva;
            textoMunicion.text = $"{_cargadorMostrado} / {_reservaMostrada}";
        }

        private void MostrarRecarga(EstadoArma estado)
        {
            if (panelRecarga.activeSelf != estado.Recargando)
            {
                panelRecarga.SetActive(estado.Recargando);
            }

            if (estado.Recargando)
            {
                barraRecarga.anchorMax = new Vector2(estado.ProgresoRecarga, 1f);
            }
        }

        private void AlDisparar(InfoDisparo info)
        {
            if (info.HizoDanio)
            {
                marcaAcierto.SetActive(true);
                _restoAcierto = SegundosAcierto;
            }
        }
    }
}
