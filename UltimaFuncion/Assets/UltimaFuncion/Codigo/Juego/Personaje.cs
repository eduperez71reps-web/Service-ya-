using UnityEngine;

namespace UltimaFuncion.Juego
{
    /// <summary>
    /// Une las partes de un personaje: pide órdenes y se las pasa al motor y al arma.
    /// Necesita en el mismo objeto algo que dé órdenes (<see cref="IFuenteDeOrdenes"/>).
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(MotorPersonaje), typeof(TiradorPersonaje))]
    public sealed class Personaje : MonoBehaviour
    {
        private MotorPersonaje _motor;
        private TiradorPersonaje _tirador;
        private IFuenteDeOrdenes _fuente;

        private void Awake()
        {
            _motor = GetComponent<MotorPersonaje>();
            _tirador = GetComponent<TiradorPersonaje>();
            _fuente = GetComponent<IFuenteDeOrdenes>();

            if (_fuente == null)
            {
                Debug.LogError($"El personaje '{name}' no tiene quién le dé órdenes.", this);
                enabled = false;
            }
        }

        private void Update()
        {
            float segundos = Time.deltaTime;
            OrdenesPersonaje ordenes = _fuente.LeerOrdenes(segundos);
            _motor.Mover(ordenes, segundos);
            _tirador.Actualizar(ordenes, segundos);
        }
    }
}
