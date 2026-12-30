namespace UltimaFuncion.EditorHerramientas
{
    /// <summary>Dónde se guarda cada cosa que crean los scripts del menú.</summary>
    internal static class Rutas
    {
        public const string Raiz = "Assets/UltimaFuncion/Generado";
        public const string Datos = Raiz + "/Datos";
        public const string Materiales = Raiz + "/Materiales";
        public const string Texturas = Raiz + "/Texturas";
        public const string Prefabs = Raiz + "/Prefabs";
        public const string Escenas = Raiz + "/Escenas";

        public const string DatosJugador = Datos + "/Personaje.asset";
        public const string PistolaDeClavos = Datos + "/PistolaDeClavos.asset";

        public const string TexturaPiso = Texturas + "/Piso.png";
        public const string TexturaCirculo = Texturas + "/Circulo.png";
        public const string TexturaAnillo = Texturas + "/Anillo.png";

        public const string PrefabJugador = Prefabs + "/Jugador.prefab";
        public const string PrefabBlanco = Prefabs + "/Blanco.prefab";
        public const string PrefabTrazadora = Prefabs + "/Trazadora.prefab";
        public const string PrefabChispazo = Prefabs + "/Chispazo.prefab";

        public const string EscenaDePrueba = Escenas + "/MapaDePrueba.unity";
    }
}
