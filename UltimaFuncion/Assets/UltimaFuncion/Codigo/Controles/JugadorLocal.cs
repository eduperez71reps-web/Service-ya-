using UltimaFuncion.Juego;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UltimaFuncion.Controles
{
    /// <summary>
    /// Convierte los toques, o el teclado y el mouse, en órdenes para el personaje.
    /// Es lo único que sabe de controles: el personaje solo recibe <see cref="OrdenesPersonaje"/>.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class JugadorLocal : MonoBehaviour, IFuenteDeOrdenes
    {
        private const float PitchMinimo = -55f;
        private const float PitchMaximo = 60f;

        // Con la palanca casi a fondo, el personaje corre.
        private const float PalancaParaCorrer = 0.95f;

        [SerializeField] private CamaraTerceraPersona camara;
        [SerializeField] private ControlesTactiles tactiles;
        [SerializeField, Min(1f)] private float distanciaDeMira = 100f;

        [Header("Sensibilidad")]
        [SerializeField, Tooltip("Grados por píxel de mouse."), Range(0.01f, 1f)]
        private float sensibilidadMouse = 0.1f;
        [SerializeField, Tooltip("Grados al arrastrar el dedo todo el alto de la pantalla."), Range(30f, 400f)]
        private float sensibilidadTactil = 160f;
        [SerializeField, Tooltip("Se multiplica al apuntar."), Range(0.1f, 1f)]
        private float factorApuntando = 0.55f;

        private AccionesTeclado _teclado;
        private bool _esperarSoltarDisparo;

        public float Yaw { get; private set; }
        public float Pitch { get; private set; }
        public bool Apuntando { get; private set; }

        private void Awake()
        {
            _teclado = new AccionesTeclado();
            Yaw = transform.eulerAngles.y;
        }

        private void OnEnable() => _teclado.Activar();

        private void OnDisable()
        {
            _teclado.Desactivar();
            FijarCursor(false);
        }

        private void OnDestroy() => _teclado.Dispose();

        private void Start()
        {
            // UnityEngine.Device también responde bien dentro del simulador de celulares de Unity.
            bool esCelular = UnityEngine.Device.Application.isMobilePlatform;
            tactiles.Mostrar(esCelular);
            FijarCursor(!esCelular);
        }

        public OrdenesPersonaje LeerOrdenes(float segundos)
        {
            ElegirControles();

            OrdenesPersonaje ordenes = default;
            Vector2 giro = Vector2.zero;

            if (tactiles.Visibles)
            {
                LeerTactiles(ref ordenes, ref giro);
            }
            else if (Cursor.lockState == CursorLockMode.Locked)
            {
                LeerMouse(ref ordenes, ref giro);
            }

            LeerTeclas(ref ordenes);

            if (ordenes.Apuntar)
            {
                giro *= factorApuntando;
            }

            Yaw = Mathf.Repeat(Yaw + giro.x, 360f);
            Pitch = Mathf.Clamp(Pitch - giro.y, PitchMinimo, PitchMaximo);
            Apuntando = ordenes.Apuntar;

            ordenes.Yaw = Yaw;
            ordenes.Pitch = Pitch;
            ordenes.PuntoDeMira = camara.CalcularPuntoDeMira(distanciaDeMira);
            return ordenes;
        }

        private void ElegirControles()
        {
            if (_teclado.AlternarTactil)
            {
                bool mostrar = !tactiles.Visibles;
                tactiles.Mostrar(mostrar);
                FijarCursor(!mostrar);
                return;
            }

            if (tactiles.Visibles)
            {
                return;
            }

            Touchscreen pantalla = Touchscreen.current;
            if (pantalla != null && pantalla.primaryTouch.press.wasPressedThisFrame)
            {
                tactiles.Mostrar(true);
                FijarCursor(false);
            }
            else if (_teclado.SoltarCursor)
            {
                FijarCursor(false);
            }
        }

        private void LeerTactiles(ref OrdenesPersonaje ordenes, ref Vector2 giro)
        {
            ordenes.Mover = tactiles.Mover;
            ordenes.Correr = ordenes.Mover.magnitude >= PalancaParaCorrer;
            ordenes.Apuntar = tactiles.Apuntar;
            ordenes.Disparar = tactiles.Disparar;
            ordenes.Recargar = tactiles.ConsumirRecarga();
            ordenes.Saltar = tactiles.ConsumirSalto();
            giro = tactiles.ConsumirMirada() * sensibilidadTactil;
        }

        private void LeerMouse(ref OrdenesPersonaje ordenes, ref Vector2 giro)
        {
            ordenes.Apuntar = _teclado.Apuntar;
            _esperarSoltarDisparo &= _teclado.Disparar;
            ordenes.Disparar = _teclado.Disparar && !_esperarSoltarDisparo;
            giro = _teclado.Mirar * sensibilidadMouse;
        }

        // Las teclas funcionan siempre, incluso con los controles táctiles a la vista.
        private void LeerTeclas(ref OrdenesPersonaje ordenes)
        {
            Vector2 mover = _teclado.Mover;
            if (mover != Vector2.zero)
            {
                ordenes.Mover = mover;
                ordenes.Correr = _teclado.Correr;
            }

            ordenes.Recargar |= _teclado.Recargar;
            ordenes.Saltar |= _teclado.Saltar;
        }

        private void LateUpdate()
        {
            // El primer clic solo captura el mouse: recién se dispara con el siguiente.
            if (!tactiles.Visibles && Cursor.lockState != CursorLockMode.Locked && _teclado.DispararRecien)
            {
                _esperarSoltarDisparo = true;
                FijarCursor(true);
            }
        }

        private static void FijarCursor(bool fijo)
        {
            Cursor.lockState = fijo ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !fijo;
        }
    }
}
