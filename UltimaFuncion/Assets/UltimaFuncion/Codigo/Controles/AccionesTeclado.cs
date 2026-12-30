using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UltimaFuncion.Controles
{
    /// <summary>Teclado y mouse, para probar en la PC. Usa el Input System de Unity.</summary>
    public sealed class AccionesTeclado : IDisposable
    {
        private readonly InputActionMap _mapa = new InputActionMap("Jugador");
        private readonly InputAction _mover;
        private readonly InputAction _mirar;
        private readonly InputAction _disparar;
        private readonly InputAction _apuntar;
        private readonly InputAction _recargar;
        private readonly InputAction _saltar;
        private readonly InputAction _correr;
        private readonly InputAction _soltarCursor;
        private readonly InputAction _alternarTactil;

        public AccionesTeclado()
        {
            _mover = _mapa.AddAction("Mover", InputActionType.Value);
            _mover.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");
            _mover.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/upArrow")
                .With("Down", "<Keyboard>/downArrow")
                .With("Left", "<Keyboard>/leftArrow")
                .With("Right", "<Keyboard>/rightArrow");

            _mirar = _mapa.AddAction("Mirar", InputActionType.Value, "<Mouse>/delta");
            _disparar = _mapa.AddAction("Disparar", InputActionType.Button, "<Mouse>/leftButton");
            _apuntar = _mapa.AddAction("Apuntar", InputActionType.Button, "<Mouse>/rightButton");
            _recargar = _mapa.AddAction("Recargar", InputActionType.Button, "<Keyboard>/r");
            _saltar = _mapa.AddAction("Saltar", InputActionType.Button, "<Keyboard>/space");
            _correr = _mapa.AddAction("Correr", InputActionType.Button, "<Keyboard>/leftShift");
            _soltarCursor = _mapa.AddAction("Soltar cursor", InputActionType.Button, "<Keyboard>/escape");
            _alternarTactil = _mapa.AddAction("Alternar controles tactiles", InputActionType.Button, "<Keyboard>/t");
        }

        public Vector2 Mover => _mover.ReadValue<Vector2>();

        /// <summary>Píxeles que se movió el mouse en este cuadro.</summary>
        public Vector2 Mirar => _mirar.ReadValue<Vector2>();

        public bool Disparar => _disparar.IsPressed();
        public bool DispararRecien => _disparar.WasPressedThisFrame();
        public bool Apuntar => _apuntar.IsPressed();
        public bool Correr => _correr.IsPressed();
        public bool Recargar => _recargar.WasPressedThisFrame();
        public bool Saltar => _saltar.WasPressedThisFrame();
        public bool SoltarCursor => _soltarCursor.WasPressedThisFrame();
        public bool AlternarTactil => _alternarTactil.WasPressedThisFrame();

        public void Activar() => _mapa.Enable();

        public void Desactivar() => _mapa.Disable();

        public void Dispose() => _mapa.Dispose();
    }
}
