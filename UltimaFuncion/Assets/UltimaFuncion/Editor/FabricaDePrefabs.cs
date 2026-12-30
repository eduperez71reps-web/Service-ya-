using System;
using UltimaFuncion.Controles;
using UltimaFuncion.Interfaz;
using UltimaFuncion.Juego;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UltimaFuncion.EditorHerramientas
{
    /// <summary>
    /// Arma los prefabs con formas simples. Todo lo que se ve cuelga de "Visual":
    /// para poner arte definitivo alcanza con reemplazar ese objeto.
    /// </summary>
    internal static class FabricaDePrefabs
    {
        public static void Crear()
        {
            Guardar(ArmarTrazadora(), Rutas.PrefabTrazadora);
            Guardar(ArmarChispazo(), Rutas.PrefabChispazo);
            Guardar(ArmarBlanco(), Rutas.PrefabBlanco);
            Guardar(ArmarJugador(), Rutas.PrefabJugador);
        }

        private static void Guardar(GameObject modelo, string ruta)
        {
            // Al guardar en la misma ruta Unity actualiza el prefab, no crea otro.
            try
            {
                PrefabUtility.SaveAsPrefabAsset(modelo, ruta, out bool guardado);
                if (!guardado)
                {
                    throw new InvalidOperationException($"No se pudo guardar el prefab '{ruta}'.");
                }
            }
            finally
            {
                Object.DestroyImmediate(modelo);
            }
        }

        private static GameObject ArmarTrazadora() =>
            Utiles.Pieza(PrimitiveType.Cube, "Trazadora", null, Vector3.zero, new Vector3(0.04f, 0.04f, 0.6f), Materiales.Clavo, conSombra: false);

        private static GameObject ArmarChispazo() =>
            Utiles.Pieza(PrimitiveType.Cube, "Chispazo", null, Vector3.zero, Vector3.one, Materiales.LuzCalida, conSombra: false);

        private static GameObject ArmarBlanco()
        {
            var raiz = new GameObject("Blanco");
            var daniable = raiz.AddComponent<Daniable>();
            var blanco = raiz.AddComponent<BlancoDePractica>();

            Transform articulacion = Utiles.Vacio("Articulacion", raiz.transform, Vector3.zero).transform;
            var choque = articulacion.gameObject.AddComponent<BoxCollider>();
            choque.center = new Vector3(0f, 1.45f, -0.02f);
            choque.size = new Vector3(1.15f, 1.15f, 0.18f);

            Transform visual = Utiles.Vacio("Visual", articulacion, Vector3.zero).transform;
            Utiles.Pieza(PrimitiveType.Cube, "Poste", visual, new Vector3(0f, 0.45f, 0.03f), new Vector3(0.12f, 0.9f, 0.08f), Materiales.Madera);
            GameObject disco = ArmarDisco("Disco", visual, 1.2f, 0f, Materiales.Rojo);
            ArmarDisco("Aro", visual, 0.8f, -0.03f, Materiales.Crema);
            ArmarDisco("Centro", visual, 0.35f, -0.06f, Materiales.Violeta);

            Transform barra = Utiles.Vacio("Barra de vida", raiz.transform, new Vector3(0f, 2.4f, 0f)).transform;
            Utiles.Pieza(PrimitiveType.Cube, "Fondo", barra, new Vector3(0f, 0f, 0.02f), new Vector3(1.26f, 0.18f, 0.02f), Materiales.VidaFondo, conSombra: false);
            Transform relleno = Utiles.Vacio("Relleno", barra, new Vector3(-0.6f, 0f, 0f)).transform;
            Utiles.Pieza(PrimitiveType.Cube, "Color", relleno, new Vector3(0.6f, 0f, -0.01f), new Vector3(1.2f, 0.12f, 0.02f), Materiales.VidaRelleno, conSombra: false);

            Utiles.Asignar(blanco, "articulacion", articulacion);
            Utiles.Asignar(blanco, "disco", disco.GetComponent<Renderer>());
            Utiles.Asignar(blanco, "materialNormal", Materiales.Rojo);
            Utiles.Asignar(blanco, "materialDestello", Materiales.Destello);

            var barraDeVida = barra.gameObject.AddComponent<BarraDeVidaMundo>();
            Utiles.Asignar(barraDeVida, "daniable", daniable);
            Utiles.Asignar(barraDeVida, "relleno", relleno);
            return raiz;
        }

        private static GameObject ArmarDisco(string nombre, Transform padre, float diametro, float profundidad, Material material)
        {
            GameObject disco = Utiles.Pieza(
                PrimitiveType.Cylinder, nombre, padre, new Vector3(0f, 1.45f, profundidad), new Vector3(diametro, 0.04f, diametro), material);
            disco.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            return disco;
        }

        // El Acomodador: uniforme rojo, pantalón azul y gorra de cine.
        private static GameObject ArmarJugador()
        {
            var raiz = new GameObject("Jugador") { tag = "Player" };

            var controlador = raiz.AddComponent<CharacterController>();
            controlador.height = 1.9f;
            controlador.center = new Vector3(0f, 0.98f, 0f);
            controlador.radius = 0.35f;
            controlador.skinWidth = 0.03f;
            controlador.stepOffset = 0.35f;
            controlador.slopeLimit = 50f;
            controlador.minMoveDistance = 0f;

            var motor = raiz.AddComponent<MotorPersonaje>();
            var tirador = raiz.AddComponent<TiradorPersonaje>();
            raiz.AddComponent<JugadorLocal>();
            raiz.AddComponent<Personaje>();

            Transform ojos = Utiles.Vacio("Ojos", raiz.transform, new Vector3(0f, 1.55f, 0f)).transform;
            Transform pivoteArma = Utiles.Vacio("Pivote del arma", raiz.transform, new Vector3(0.34f, 1.2f, 0.05f)).transform;
            Transform boca = Utiles.Vacio("Boca del arma", pivoteArma, new Vector3(0f, 0.08f, 0.82f)).transform;

            Transform cuerpo = Utiles.Vacio("Visual", raiz.transform, Vector3.zero).transform;
            Utiles.Pieza(PrimitiveType.Cube, "Pierna izquierda", cuerpo, new Vector3(-0.14f, 0.32f, 0f), new Vector3(0.2f, 0.64f, 0.24f), Materiales.Azul);
            Utiles.Pieza(PrimitiveType.Cube, "Pierna derecha", cuerpo, new Vector3(0.14f, 0.32f, 0f), new Vector3(0.2f, 0.64f, 0.24f), Materiales.Azul);
            Utiles.Pieza(PrimitiveType.Cube, "Torso", cuerpo, new Vector3(0f, 0.96f, 0f), new Vector3(0.54f, 0.66f, 0.32f), Materiales.Rojo);
            Utiles.Pieza(PrimitiveType.Cube, "Botones", cuerpo, new Vector3(0f, 0.98f, 0.165f), new Vector3(0.06f, 0.5f, 0.02f), Materiales.LuzCalida, conSombra: false);
            Utiles.Pieza(PrimitiveType.Cube, "Brazo izquierdo", cuerpo, new Vector3(-0.35f, 0.96f, 0f), new Vector3(0.14f, 0.58f, 0.18f), Materiales.Rojo);
            Utiles.Pieza(PrimitiveType.Sphere, "Cabeza", cuerpo, new Vector3(0f, 1.49f, 0f), new Vector3(0.38f, 0.4f, 0.38f), Materiales.Piel);
            Utiles.Pieza(PrimitiveType.Cylinder, "Gorra", cuerpo, new Vector3(0f, 1.71f, 0f), new Vector3(0.36f, 0.08f, 0.36f), Materiales.Violeta);
            Utiles.Pieza(PrimitiveType.Cylinder, "Cinta de la gorra", cuerpo, new Vector3(0f, 1.65f, 0f), new Vector3(0.38f, 0.02f, 0.38f), Materiales.LuzCalida);

            Transform arma = Utiles.Vacio("Visual", pivoteArma, Vector3.zero).transform;
            Utiles.Pieza(PrimitiveType.Cube, "Brazo derecho", arma, new Vector3(0f, -0.02f, 0.2f), new Vector3(0.14f, 0.14f, 0.5f), Materiales.Rojo);
            Utiles.Pieza(PrimitiveType.Cube, "Empuñadura", arma, new Vector3(0f, 0f, 0.5f), new Vector3(0.07f, 0.2f, 0.1f), Materiales.Madera);
            Utiles.Pieza(PrimitiveType.Cube, "Cuerpo de la clavadora", arma, new Vector3(0f, 0.08f, 0.56f), new Vector3(0.1f, 0.13f, 0.34f), Materiales.Metal);
            Utiles.Pieza(PrimitiveType.Cube, "Punta", arma, new Vector3(0f, 0.08f, 0.77f), new Vector3(0.05f, 0.05f, 0.1f), Materiales.LuzCalida);

            Utiles.Asignar(motor, "datos", Utiles.Cargar<DatosPersonaje>(Rutas.DatosJugador));
            Utiles.Asignar(tirador, "arma", Utiles.Cargar<DatosArma>(Rutas.PistolaDeClavos));
            Utiles.Asignar(tirador, "ojos", ojos);
            Utiles.Asignar(tirador, "pivoteArma", pivoteArma);
            Utiles.Asignar(tirador, "boca", boca);
            return raiz;
        }
    }
}
