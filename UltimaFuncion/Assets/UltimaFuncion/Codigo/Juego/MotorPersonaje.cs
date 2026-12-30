using UnityEngine;

namespace UltimaFuncion.Juego
{
    /// <summary>Mueve, gira y hace saltar al personaje según las órdenes que recibe.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CharacterController))]
    public sealed class MotorPersonaje : MonoBehaviour
    {
        // Margen para saltar justo después de dejar el piso.
        private const float MargenSalto = 0.12f;
        private const float EmpujeAlPiso = -2f;

        [SerializeField] private DatosPersonaje datos;

        private CharacterController _controlador;
        private Vector3 _velocidadPlana;
        private float _velocidadVertical;
        private float _segundosEnElAire;

        private void Awake()
        {
            _controlador = GetComponent<CharacterController>();
        }

        public void Mover(in OrdenesPersonaje ordenes, float segundos)
        {
            if (segundos <= 0f)
            {
                return;
            }

            Quaternion giro = Quaternion.Euler(0f, ordenes.Yaw, 0f);
            transform.rotation = giro;

            Vector2 entrada = Vector2.ClampMagnitude(ordenes.Mover, 1f);
            Vector3 deseada = giro * new Vector3(entrada.x, 0f, entrada.y) * ElegirVelocidad(ordenes, entrada);
            _velocidadPlana = Vector3.MoveTowards(_velocidadPlana, deseada, datos.Aceleracion * segundos);

            ActualizarCaida(ordenes.Saltar, segundos);

            Vector3 paso = _velocidadPlana + Vector3.up * _velocidadVertical;
            CollisionFlags choque = _controlador.Move(paso * segundos);

            if ((choque & CollisionFlags.Above) != 0 && _velocidadVertical > 0f)
            {
                _velocidadVertical = 0f;
            }
        }

        private float ElegirVelocidad(in OrdenesPersonaje ordenes, Vector2 entrada)
        {
            if (ordenes.Apuntar)
            {
                return datos.VelocidadApuntando;
            }

            // Solo se corre hacia adelante.
            return ordenes.Correr && entrada.y > 0.1f ? datos.VelocidadCorrer : datos.VelocidadCaminar;
        }

        private void ActualizarCaida(bool saltar, float segundos)
        {
            if (_controlador.isGrounded)
            {
                _segundosEnElAire = 0f;
                if (_velocidadVertical < 0f)
                {
                    _velocidadVertical = EmpujeAlPiso;
                }
            }
            else
            {
                _segundosEnElAire += segundos;
            }

            if (saltar && _segundosEnElAire <= MargenSalto && _velocidadVertical <= 0f)
            {
                _velocidadVertical = datos.ImpulsoSalto;
                _segundosEnElAire = MargenSalto + 1f;
            }

            _velocidadVertical -= datos.Gravedad * segundos;
        }
    }
}
