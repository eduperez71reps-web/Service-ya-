using System;
using System.Linq;
using UltimaFuncion.Controles;
using UltimaFuncion.Juego;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace UltimaFuncion.EditorHerramientas
{
    /// <summary>Construye el mapa de prueba de la etapa 1 en la escena vacía que esté abierta y lo guarda.</summary>
    internal static class EscenaDePrueba
    {
        private const float Lado = 60f;
        private static readonly Color ColorNoche = new Color(0.05f, 0.06f, 0.13f);

        public static void Construir(Scene escena)
        {
            CrearAmbiente();
            CrearEscenario();
            CrearBlancos();
            CrearJugadorYControles();

            if (!EditorSceneManager.SaveScene(escena, Rutas.EscenaDePrueba))
            {
                throw new InvalidOperationException($"No se pudo guardar la escena '{Rutas.EscenaDePrueba}'.");
            }

            AgregarAlJuego();
        }

        private static void CrearAmbiente()
        {
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.3f, 0.33f, 0.48f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = ColorNoche;
            RenderSettings.fogStartDistance = 30f;
            RenderSettings.fogEndDistance = 85f;

            Transform grupo = new GameObject("Luces").transform;

            // La luna es la única luz con sombras.
            Light luna = CrearLuz("Luna", grupo, LightType.Directional, new Color(0.62f, 0.72f, 1f), 1f);
            luna.transform.rotation = Quaternion.Euler(48f, -35f, 0f);
            luna.shadows = LightShadows.Hard;
            luna.shadowStrength = 0.8f;
            RenderSettings.sun = luna;

            CrearFarol(grupo, new Vector3(-9f, 0f, -12f), conLuz: true);
            CrearFarol(grupo, new Vector3(9f, 0f, 4f), conLuz: true);
            CrearFarol(grupo, new Vector3(-9f, 0f, 14f), conLuz: false);
            CrearFarol(grupo, new Vector3(20f, 0f, -18f), conLuz: false);
        }

        private static void CrearFarol(Transform padre, Vector3 posicion, bool conLuz)
        {
            Transform farol = Utiles.Vacio("Farol", padre, posicion).transform;
            Utiles.Solido(PrimitiveType.Cube, "Poste", farol, new Vector3(0f, 1.9f, 0f), new Vector3(0.16f, 3.8f, 0.16f), Materiales.Metal);
            Utiles.Pieza(PrimitiveType.Sphere, "Bombita", farol, new Vector3(0f, 4f, 0f), Vector3.one * 0.5f, Materiales.LuzCalida, conSombra: false);

            if (conLuz)
            {
                Light luz = CrearLuz("Luz", farol, LightType.Point, new Color(1f, 0.75f, 0.4f), 18f);
                luz.transform.localPosition = new Vector3(0f, 3.7f, 0f);
                luz.range = 14f;
                luz.shadows = LightShadows.None;
            }
        }

        private static Light CrearLuz(string nombre, Transform padre, LightType tipo, Color color, float intensidad)
        {
            var luz = Utiles.Vacio(nombre, padre, Vector3.zero).AddComponent<Light>();
            luz.type = tipo;
            luz.color = color;
            luz.intensity = intensidad;
            return luz;
        }

        private static void CrearEscenario()
        {
            Transform grupo = new GameObject("Escenario").transform;
            float medio = Lado / 2f;

            Utiles.Solido(PrimitiveType.Cube, "Piso", grupo, new Vector3(0f, -0.5f, 0f), new Vector3(Lado, 1f, Lado), Materiales.Piso);
            Utiles.Solido(PrimitiveType.Cube, "Muro norte", grupo, new Vector3(0f, 2f, medio), new Vector3(Lado, 4f, 1f), Materiales.Muro);
            Utiles.Solido(PrimitiveType.Cube, "Muro sur", grupo, new Vector3(0f, 2f, -medio), new Vector3(Lado, 4f, 1f), Materiales.Muro);
            Utiles.Solido(PrimitiveType.Cube, "Muro este", grupo, new Vector3(medio, 2f, 0f), new Vector3(1f, 4f, Lado), Materiales.Muro);
            Utiles.Solido(PrimitiveType.Cube, "Muro oeste", grupo, new Vector3(-medio, 2f, 0f), new Vector3(1f, 4f, Lado), Materiales.Muro);

            Utiles.Solido(PrimitiveType.Cube, "Cajon chico", grupo, new Vector3(6f, 0.5f, -16f), Vector3.one, Materiales.Madera);
            Utiles.Solido(PrimitiveType.Cube, "Cajon grande", grupo, new Vector3(7.6f, 0.9f, -15.6f), Vector3.one * 1.8f, Materiales.Madera);
            Utiles.Solido(PrimitiveType.Cube, "Valla baja", grupo, new Vector3(6f, 0.5f, -7f), new Vector3(4f, 1f, 0.4f), Materiales.Rojo);
            Utiles.Solido(PrimitiveType.Cube, "Valla alta", grupo, new Vector3(-8f, 1.1f, -4f), new Vector3(4f, 2.2f, 0.4f), Materiales.Violeta);

            CrearTarimaConRampa(grupo);
            CrearPuesto(grupo, new Vector3(-17f, 0f, 2f));
            CrearBoleteria(grupo, new Vector3(-19f, 0f, -18f));
            CrearCalesita(grupo, new Vector3(13f, 0f, 17f));
        }

        private static void CrearTarimaConRampa(Transform padre)
        {
            Transform grupo = Utiles.Vacio("Tarima", padre, new Vector3(18f, 0f, 0f)).transform;
            Utiles.Solido(PrimitiveType.Cube, "Tarima", grupo, new Vector3(0f, 1f, 1f), new Vector3(7f, 2f, 6f), Materiales.Madera);

            // La rampa sube 2 metros en 7, hasta el borde de la tarima.
            GameObject rampa = Utiles.Solido(PrimitiveType.Cube, "Rampa", grupo, new Vector3(0f, 0.856f, -5.459f), new Vector3(4f, 0.3f, 7.28f), Materiales.Metal);
            rampa.transform.localRotation = Quaternion.Euler(-15.95f, 0f, 0f);
        }

        private static void CrearPuesto(Transform padre, Vector3 posicion)
        {
            Transform grupo = Utiles.Vacio("Puesto de feria", padre, posicion).transform;
            Utiles.Solido(PrimitiveType.Cube, "Mostrador", grupo, new Vector3(0f, 0.55f, -1.5f), new Vector3(6f, 1.1f, 0.7f), Materiales.Rojo);
            Utiles.Solido(PrimitiveType.Cube, "Fondo", grupo, new Vector3(0f, 1.5f, 1.6f), new Vector3(6f, 3f, 0.2f), Materiales.Azul);

            for (int i = 0; i < 6; i++)
            {
                Material tela = i % 2 == 0 ? Materiales.Rojo : Materiales.Crema;
                Utiles.Solido(PrimitiveType.Cube, "Toldo " + (i + 1), grupo, new Vector3(-2.5f + i, 3.1f, -0.1f), new Vector3(1f, 0.15f, 3.8f), tela);
            }

            Utiles.Solido(PrimitiveType.Cube, "Parante izquierdo", grupo, new Vector3(-2.9f, 1.5f, -1.5f), new Vector3(0.15f, 3f, 0.15f), Materiales.Madera);
            Utiles.Solido(PrimitiveType.Cube, "Parante derecho", grupo, new Vector3(2.9f, 1.5f, -1.5f), new Vector3(0.15f, 3f, 0.15f), Materiales.Madera);
        }

        private static void CrearBoleteria(Transform padre, Vector3 posicion)
        {
            Transform grupo = Utiles.Vacio("Boleteria", padre, posicion).transform;
            Utiles.Solido(PrimitiveType.Cube, "Casilla", grupo, new Vector3(0f, 1.4f, 0f), new Vector3(3f, 2.8f, 3f), Materiales.Crema);
            Utiles.Solido(PrimitiveType.Cube, "Techo", grupo, new Vector3(0f, 2.95f, 0f), new Vector3(3.6f, 0.3f, 3.6f), Materiales.Rojo);
            Utiles.Solido(PrimitiveType.Cube, "Ventanilla", grupo, new Vector3(1.5f, 1.6f, 0f), new Vector3(0.1f, 0.9f, 1.4f), Materiales.Azul);
        }

        private static void CrearCalesita(Transform padre, Vector3 posicion)
        {
            Transform grupo = Utiles.Vacio("Calesita", padre, posicion).transform;
            Utiles.Solido(PrimitiveType.Cylinder, "Plataforma", grupo, new Vector3(0f, 0.12f, 0f), new Vector3(9f, 0.12f, 9f), Materiales.Madera);
            Utiles.Solido(PrimitiveType.Cylinder, "Eje", grupo, new Vector3(0f, 1.8f, 0f), new Vector3(1.2f, 1.7f, 1.2f), Materiales.Crema);
            Utiles.Solido(PrimitiveType.Cylinder, "Techo", grupo, new Vector3(0f, 3.6f, 0f), new Vector3(9.4f, 0.15f, 9.4f), Materiales.Rojo);
            Utiles.Solido(PrimitiveType.Cylinder, "Punta", grupo, new Vector3(0f, 4f, 0f), new Vector3(5f, 0.3f, 5f), Materiales.Crema);
        }

        private static void CrearBlancos()
        {
            Transform grupo = new GameObject("Blancos").transform;
            CrearBlanco(grupo, "Blanco cerca", new Vector3(-3.5f, 0f, -10f));
            CrearBlanco(grupo, "Blanco medio", new Vector3(3f, 0f, 0f));
            CrearBlanco(grupo, "Blanco lejos", new Vector3(-1.5f, 0f, 14f));
        }

        private static void CrearBlanco(Transform padre, string nombre, Vector3 posicion)
        {
            GameObject blanco = Copiar(Rutas.PrefabBlanco, nombre, posicion);
            blanco.transform.SetParent(padre, true);
        }

        private static void CrearJugadorYControles()
        {
            GameObject jugador = Copiar(Rutas.PrefabJugador, "Jugador", new Vector3(0f, 0.05f, -22f));
            var local = jugador.GetComponent<JugadorLocal>();
            var tirador = jugador.GetComponent<TiradorPersonaje>();

            var objetoCamara = new GameObject("Camara principal", typeof(Camera), typeof(AudioListener)) { tag = "MainCamera" };
            objetoCamara.transform.position = new Vector3(0.65f, 1.9f, -25.4f);
            var lente = objetoCamara.GetComponent<Camera>();
            lente.clearFlags = CameraClearFlags.SolidColor;
            lente.backgroundColor = ColorNoche;
            lente.nearClipPlane = 0.1f;
            lente.farClipPlane = 100f;
            var camara = objetoCamara.AddComponent<CamaraTerceraPersona>();
            Utiles.Asignar(camara, "jugador", local);

            var efectos = new GameObject("Efectos de disparo").AddComponent<EfectosDisparo>();
            Utiles.Asignar(efectos, "prefabTrazadora", Utiles.Cargar<GameObject>(Rutas.PrefabTrazadora));
            Utiles.Asignar(efectos, "prefabChispazo", Utiles.Cargar<GameObject>(Rutas.PrefabChispazo));
            Utiles.Asignar(efectos, "tiradoresIniciales", new UnityEngine.Object[] { tirador });

            FabricaDeInterfaz.CrearSistemaDeEventos();
            FabricaDeInterfaz.CrearHud(tirador);
            ControlesTactiles tactiles = FabricaDeInterfaz.CrearControlesTactiles();

            Utiles.Asignar(local, "camara", camara);
            Utiles.Asignar(local, "tactiles", tactiles);
        }

        private static GameObject Copiar(string prefab, string nombre, Vector3 posicion)
        {
            var copia = (GameObject)PrefabUtility.InstantiatePrefab(Utiles.Cargar<GameObject>(prefab));
            copia.name = nombre;
            copia.transform.position = posicion;
            return copia;
        }

        private static void AgregarAlJuego()
        {
            if (EditorBuildSettings.scenes.Any(e => e.path == Rutas.EscenaDePrueba && e.enabled))
            {
                return;
            }

            EditorBuildSettings.scenes = EditorBuildSettings.scenes
                .Where(e => e.path != Rutas.EscenaDePrueba)
                .Append(new EditorBuildSettingsScene(Rutas.EscenaDePrueba, true))
                .ToArray();
        }
    }
}
