using System;
using System.IO;
using UltimaFuncion.Juego;
using UnityEditor;
using UnityEngine;

namespace UltimaFuncion.EditorHerramientas
{
    /// <summary>
    /// Crea datos, texturas y materiales. Si ya existen, los reutiliza:
    /// los datos (vida, daño, velocidades) nunca se pisan; las texturas y los materiales se rehacen en el mismo archivo.
    /// </summary>
    internal static class FabricaDeAssets
    {
        public static void Crear()
        {
            foreach (string carpeta in new[] { Rutas.Datos, Rutas.Materiales, Rutas.Texturas, Rutas.Prefabs, Rutas.Escenas })
            {
                Utiles.AsegurarCarpeta(carpeta);
            }

            CrearDatos();
            CrearTexturas();
            Materiales.Crear();
            AssetDatabase.SaveAssets();
        }

        private static void CrearDatos()
        {
            CrearSiFalta<DatosPersonaje>(Rutas.DatosJugador);
            DatosArma pistola = CrearSiFalta<DatosArma>(Rutas.PistolaDeClavos, out bool esNueva);
            if (esNueva)
            {
                // El resto de los valores iniciales son los que trae DatosArma.
                Utiles.Asignar(pistola, "nombre", "Pistola de clavos");
            }
        }

        private static void CrearSiFalta<T>(string ruta) where T : ScriptableObject => CrearSiFalta<T>(ruta, out _);

        private static T CrearSiFalta<T>(string ruta, out bool esNueva) where T : ScriptableObject
        {
            T datos = AssetDatabase.LoadAssetAtPath<T>(ruta);
            esNueva = datos == null;
            if (esNueva)
            {
                datos = ScriptableObject.CreateInstance<T>();
                AssetDatabase.CreateAsset(datos, ruta);
            }

            return datos;
        }

        private static void CrearTexturas()
        {
            GuardarTextura(Rutas.TexturaPiso, 128, PintarPiso);
            GuardarTextura(Rutas.TexturaCirculo, 256, (x, y) => new Color(1f, 1f, 1f, Borde(0.98f - Radio(x, y))));
            GuardarTextura(Rutas.TexturaAnillo, 256, (x, y) =>
            {
                float radio = Radio(x, y);
                return new Color(1f, 1f, 1f, Mathf.Min(Borde(0.98f - radio), Borde(radio - 0.88f)));
            });

            ConfigurarTextura(Rutas.TexturaPiso, esSprite: false);
            ConfigurarTextura(Rutas.TexturaCirculo, esSprite: true);
            ConfigurarTextura(Rutas.TexturaAnillo, esSprite: true);
        }

        // Baldosas gastadas en damero, para que se note el movimiento.
        private static Color PintarPiso(float x, float y)
        {
            bool clara = (x < 0.5f) == (y < 0.5f);
            float dentroX = Mathf.Repeat(x * 2f, 1f);
            float dentroY = Mathf.Repeat(y * 2f, 1f);
            bool junta = Mathf.Min(dentroX, dentroY) < 0.04f;
            float tono = junta ? 0.45f : clara ? 1f : 0.8f;
            return new Color(tono, tono, tono, 1f);
        }

        // 0 en el centro, 1 en el borde del cuadrado.
        private static float Radio(float x, float y) => new Vector2(x - 0.5f, y - 0.5f).magnitude * 2f;

        private static float Borde(float distancia) => Mathf.Clamp01(distancia * 128f);

        private static void GuardarTextura(string ruta, int lado, Func<float, float, Color> pintar)
        {
            var textura = new Texture2D(lado, lado, TextureFormat.RGBA32, false);
            var pixeles = new Color[lado * lado];
            for (int y = 0; y < lado; y++)
            {
                for (int x = 0; x < lado; x++)
                {
                    pixeles[y * lado + x] = pintar((x + 0.5f) / lado, (y + 0.5f) / lado);
                }
            }

            textura.SetPixels(pixeles);
            textura.Apply();
            File.WriteAllBytes(ruta, textura.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(textura);
            AssetDatabase.ImportAsset(ruta);
        }

        private static void ConfigurarTextura(string ruta, bool esSprite)
        {
            var importador = (TextureImporter)AssetImporter.GetAtPath(ruta);
            importador.textureType = esSprite ? TextureImporterType.Sprite : TextureImporterType.Default;
            importador.mipmapEnabled = !esSprite;
            importador.wrapMode = esSprite ? TextureWrapMode.Clamp : TextureWrapMode.Repeat;
            if (esSprite)
            {
                importador.spriteImportMode = SpriteImportMode.Single;
                importador.alphaIsTransparency = true;
            }

            importador.SaveAndReimport();
        }
    }

    /// <summary>Paleta de materiales de la feria. Todos usan sombreadores baratos para celulares.</summary>
    internal static class Materiales
    {
        private const string ConLuz = "Universal Render Pipeline/Simple Lit";
        private const string SinLuz = "Universal Render Pipeline/Unlit";

        public static Material Piso => Buscar("Piso");
        public static Material Madera => Buscar("Madera");
        public static Material Metal => Buscar("Metal");
        public static Material Muro => Buscar("Muro");
        public static Material Rojo => Buscar("Rojo");
        public static Material Crema => Buscar("Crema");
        public static Material Violeta => Buscar("Violeta");
        public static Material Azul => Buscar("Azul");
        public static Material Piel => Buscar("Piel");
        public static Material LuzCalida => Buscar("LuzCalida");
        public static Material Destello => Buscar("Destello");
        public static Material Clavo => Buscar("Clavo");
        public static Material VidaFondo => Buscar("VidaFondo");
        public static Material VidaRelleno => Buscar("VidaRelleno");

        public static void Crear()
        {
            Material piso = Guardar("Piso", ConLuz, new Color(0.42f, 0.42f, 0.5f));
            piso.SetTexture("_BaseMap", Utiles.Cargar<Texture2D>(Rutas.TexturaPiso));
            piso.SetTextureScale("_BaseMap", new Vector2(15f, 15f));

            Guardar("Madera", ConLuz, new Color(0.5f, 0.34f, 0.2f));
            Guardar("Metal", ConLuz, new Color(0.38f, 0.4f, 0.46f));
            Guardar("Muro", ConLuz, new Color(0.24f, 0.23f, 0.36f));
            Guardar("Rojo", ConLuz, new Color(0.78f, 0.17f, 0.2f));
            Guardar("Crema", ConLuz, new Color(0.93f, 0.86f, 0.68f));
            Guardar("Violeta", ConLuz, new Color(0.45f, 0.25f, 0.62f));
            Guardar("Azul", ConLuz, new Color(0.16f, 0.24f, 0.5f));
            Guardar("Piel", ConLuz, new Color(0.85f, 0.65f, 0.5f));

            Guardar("LuzCalida", SinLuz, new Color(1f, 0.82f, 0.45f));
            Guardar("Destello", SinLuz, Color.white);
            Guardar("Clavo", SinLuz, new Color(1f, 0.9f, 0.5f));
            Guardar("VidaFondo", SinLuz, new Color(0.08f, 0.08f, 0.1f));
            Guardar("VidaRelleno", SinLuz, new Color(0.35f, 0.9f, 0.4f));
        }

        private static Material Buscar(string nombre) => Utiles.Cargar<Material>(Ruta(nombre));

        private static string Ruta(string nombre) => $"{Rutas.Materiales}/{nombre}.mat";

        private static Material Guardar(string nombre, string sombreador, Color color)
        {
            Shader shader = Shader.Find(sombreador);
            if (shader == null)
            {
                throw new InvalidOperationException($"No se encontró el sombreador '{sombreador}'. ¿Está instalado URP?");
            }

            Material material = AssetDatabase.LoadAssetAtPath<Material>(Ruta(nombre));
            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, Ruta(nombre));
            }

            material.shader = shader;
            material.SetColor("_BaseColor", color);
            EditorUtility.SetDirty(material);
            return material;
        }
    }
}
