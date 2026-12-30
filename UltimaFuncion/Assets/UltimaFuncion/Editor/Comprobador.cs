using System.Collections.Generic;
using System.Linq;
using System.Text;
using UltimaFuncion.Controles;
using UltimaFuncion.Juego;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace UltimaFuncion.EditorHerramientas
{
    /// <summary>Revisa que el proyecto y el mapa de prueba estén completos y escribe el resultado en la consola.</summary>
    internal static class Comprobador
    {
        /// <summary>Revisa la escena de prueba, que tiene que estar abierta. Devuelve la lista de problemas.</summary>
        public static List<string> Revisar()
        {
            var problemas = new List<string>();
            RevisarProyecto(problemas);

            Scene escena = SceneManager.GetActiveScene();
            if (escena.path != Rutas.EscenaDePrueba)
            {
                problemas.Add("El mapa de prueba no está abierto. Usá el menú 'Ultima Funcion > Etapa 1 - Crear mapa de prueba'.");
                return problemas;
            }

            RevisarCantidades(escena, problemas);
            RevisarConexiones(escena, problemas);
            return problemas;
        }

        public static void Informar(List<string> problemas)
        {
            string encabezado = $"[Ultima Funcion] Unity {Application.unityVersion}. ";
            if (problemas.Count == 0)
            {
                Debug.Log(encabezado + "Comprobación terminada: TODO BIEN.");
                return;
            }

            var texto = new StringBuilder(encabezado).AppendLine($"Comprobación terminada: {problemas.Count} problema(s).");
            foreach (string problema in problemas)
            {
                texto.Append("- ").AppendLine(problema);
            }

            Debug.LogError(texto.ToString());
        }

        private static void RevisarProyecto(List<string> problemas)
        {
            if (GraphicsSettings.currentRenderPipeline == null)
            {
                problemas.Add("URP no está activo.");
            }

#if !ENABLE_INPUT_SYSTEM
            problemas.Add("El Input System no está activo.");
#endif

            string[] necesarios =
            {
                Rutas.DatosJugador, Rutas.PistolaDeClavos, Rutas.PrefabJugador, Rutas.PrefabBlanco,
                Rutas.PrefabTrazadora, Rutas.PrefabChispazo, Rutas.EscenaDePrueba
            };
            problemas.AddRange(necesarios
                .Where(ruta => AssetDatabase.LoadMainAssetAtPath(ruta) == null)
                .Select(ruta => $"Falta el archivo '{ruta}'."));

            if (!EditorBuildSettings.scenes.Any(e => e.path == Rutas.EscenaDePrueba && e.enabled))
            {
                problemas.Add("El mapa de prueba no está en la lista de escenas del juego.");
            }
        }

        private static void RevisarCantidades(Scene escena, List<string> problemas)
        {
            Esperar<Personaje>(escena, "jugador", 1, problemas);
            Esperar<BlancoDePractica>(escena, "blancos", 3, problemas);
            Esperar<CamaraTerceraPersona>(escena, "cámara del jugador", 1, problemas);
            Esperar<Camera>(escena, "cámaras", 1, problemas);
            Esperar<AudioListener>(escena, "oídos (AudioListener)", 1, problemas);
            Esperar<EventSystem>(escena, "sistema de eventos", 1, problemas);
            Esperar<ControlesTactiles>(escena, "controles táctiles", 1, problemas);
            Esperar<EfectosDisparo>(escena, "efectos de disparo", 1, problemas);
        }

        private static void Esperar<T>(Scene escena, string nombre, int cantidad, List<string> problemas) where T : Component
        {
            int hay = BuscarTodos<T>(escena).Count();
            if (hay != cantidad)
            {
                problemas.Add($"Tendría que haber {cantidad} de '{nombre}' y hay {hay}.");
            }
        }

        // Avisa si algún componente del juego quedó con un campo vacío o con el script perdido.
        private static void RevisarConexiones(Scene escena, List<string> problemas)
        {
            foreach (MonoBehaviour componente in BuscarTodos<MonoBehaviour>(escena))
            {
                if (componente == null)
                {
                    problemas.Add("Hay un objeto con un script perdido en la escena.");
                    continue;
                }

                string espacio = componente.GetType().Namespace;
                if (espacio == null || !espacio.StartsWith("UltimaFuncion"))
                {
                    continue;
                }

                using (var serializado = new SerializedObject(componente))
                {
                    SerializedProperty campo = serializado.GetIterator();
                    while (campo.NextVisible(true))
                    {
                        // Los campos de Unity empiezan con "m_" y pueden estar vacíos sin que sea un error.
                        if (campo.propertyType == SerializedPropertyType.ObjectReference
                            && campo.objectReferenceValue == null
                            && !campo.propertyPath.StartsWith("m_"))
                        {
                            problemas.Add($"'{componente.name}' ({componente.GetType().Name}) tiene vacío el campo '{campo.propertyPath}'.");
                        }
                    }
                }
            }
        }

        private static IEnumerable<T> BuscarTodos<T>(Scene escena) where T : Component =>
            escena.GetRootGameObjects().SelectMany(raiz => raiz.GetComponentsInChildren<T>(true));
    }
}
