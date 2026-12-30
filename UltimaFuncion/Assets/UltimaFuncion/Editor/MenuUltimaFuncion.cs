using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UltimaFuncion.EditorHerramientas
{
    /// <summary>Menú "Ultima Funcion" de la barra de arriba de Unity.</summary>
    internal static class MenuUltimaFuncion
    {
        private const string Titulo = "Última Función";

        [MenuItem("Ultima Funcion/Etapa 1 - Crear mapa de prueba", priority = 1)]
        private static void CrearEtapa1()
        {
            if (EditorApplication.isPlaying)
            {
                Avisar("Primero frená el juego con el botón de Play (▶) y volvé a intentar.");
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            try
            {
                // Se empieza de una escena vacía: por eso se puede repetir sin duplicar nada.
                Scene escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                FabricaDeAssets.Crear();
                FabricaDePrefabs.Crear();
                EscenaDePrueba.Construir(escena);
                AssetDatabase.SaveAssets();
            }
            catch (Exception error)
            {
                Debug.LogException(error);
                Avisar("Algo falló al crear el mapa. Abrí la consola (Window > General > Console), copiá el texto rojo y mandámelo.");
                return;
            }

            MostrarResultado(Comprobador.Revisar(), "El mapa de prueba está listo. Tocá Play (▶) para probarlo.");
        }

        [MenuItem("Ultima Funcion/Comprobar proyecto", priority = 100)]
        private static void Comprobar()
        {
            MostrarResultado(Comprobador.Revisar(), "Todo bien: no falta nada.");
        }

        private static void MostrarResultado(List<string> problemas, string mensajeSiEstaBien)
        {
            Comprobador.Informar(problemas);
            Avisar(problemas.Count == 0
                ? mensajeSiEstaBien
                : $"Hay {problemas.Count} problema(s). Abrí la consola (Window > General > Console), copiá el texto rojo y mandámelo.");
        }

        private static void Avisar(string mensaje) => EditorUtility.DisplayDialog(Titulo, mensaje, "Entendido");
    }
}
