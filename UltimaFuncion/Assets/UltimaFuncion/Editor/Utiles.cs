using System;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UltimaFuncion.EditorHerramientas
{
    /// <summary>Atajos para crear carpetas, piezas y conexiones entre objetos.</summary>
    internal static class Utiles
    {
        public static void AsegurarCarpeta(string ruta)
        {
            if (AssetDatabase.IsValidFolder(ruta))
            {
                return;
            }

            int corte = ruta.LastIndexOf('/');
            string padre = ruta.Substring(0, corte);
            AsegurarCarpeta(padre);
            AssetDatabase.CreateFolder(padre, ruta.Substring(corte + 1));
        }

        public static T Cargar<T>(string ruta) where T : Object
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(ruta);
            if (asset == null)
            {
                throw new InvalidOperationException($"No se encontró '{ruta}'.");
            }

            return asset;
        }

        /// <summary>Conecta un campo de un componente. Falla con un mensaje claro si el campo no existe o no acepta el valor.</summary>
        public static void Asignar(Object objetivo, string campo, Object valor)
        {
            Modificar(objetivo, campo, propiedad =>
            {
                propiedad.objectReferenceValue = valor;
                if (propiedad.objectReferenceValue != valor)
                {
                    throw new InvalidOperationException($"'{campo}' de '{objetivo.name}' no acepta '{valor}'.");
                }
            });
        }

        public static void Asignar(Object objetivo, string campo, Object[] valores)
        {
            Modificar(objetivo, campo, propiedad =>
            {
                propiedad.arraySize = valores.Length;
                for (int i = 0; i < valores.Length; i++)
                {
                    propiedad.GetArrayElementAtIndex(i).objectReferenceValue = valores[i];
                }
            });
        }

        public static void Asignar(Object objetivo, string campo, string valor) =>
            Modificar(objetivo, campo, propiedad => propiedad.stringValue = valor);

        public static void Asignar(Object objetivo, string campo, bool valor) =>
            Modificar(objetivo, campo, propiedad => propiedad.boolValue = valor);

        public static GameObject Vacio(string nombre, Transform padre, Vector3 posicion)
        {
            var objeto = new GameObject(nombre);
            objeto.transform.SetParent(padre, false);
            objeto.transform.localPosition = posicion;
            return objeto;
        }

        /// <summary>Forma simple solo para verse, sin colisión.</summary>
        public static GameObject Pieza(PrimitiveType forma, string nombre, Transform padre, Vector3 posicion, Vector3 escala, Material material, bool conSombra = true)
        {
            GameObject pieza = GameObject.CreatePrimitive(forma);
            Object.DestroyImmediate(pieza.GetComponent<Collider>());
            Colocar(pieza, nombre, padre, posicion, escala, material);
            if (!conSombra)
            {
                Renderer dibujo = pieza.GetComponent<Renderer>();
                dibujo.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                dibujo.receiveShadows = false;
            }

            return pieza;
        }

        /// <summary>Forma simple con colisión, para el escenario. Queda marcada como estática para dibujarse más rápido.</summary>
        public static GameObject Solido(PrimitiveType forma, string nombre, Transform padre, Vector3 posicion, Vector3 escala, Material material)
        {
            GameObject solido = GameObject.CreatePrimitive(forma);
            if (forma == PrimitiveType.Cylinder)
            {
                // El cilindro de Unity viene con colisión de cápsula, que no sirve para discos chatos.
                Object.DestroyImmediate(solido.GetComponent<Collider>());
                solido.AddComponent<MeshCollider>().sharedMesh = solido.GetComponent<MeshFilter>().sharedMesh;
            }

            Colocar(solido, nombre, padre, posicion, escala, material);
            GameObjectUtility.SetStaticEditorFlags(solido, StaticEditorFlags.BatchingStatic);
            return solido;
        }

        private static void Colocar(GameObject objeto, string nombre, Transform padre, Vector3 posicion, Vector3 escala, Material material)
        {
            objeto.name = nombre;
            objeto.transform.SetParent(padre, false);
            objeto.transform.localPosition = posicion;
            objeto.transform.localScale = escala;
            objeto.GetComponent<Renderer>().sharedMaterial = material;
        }

        private static void Modificar(Object objetivo, string campo, Action<SerializedProperty> cambio)
        {
            using (var serializado = new SerializedObject(objetivo))
            {
                SerializedProperty propiedad = serializado.FindProperty(campo);
                if (propiedad == null)
                {
                    throw new InvalidOperationException($"'{objetivo.GetType().Name}' no tiene el campo '{campo}'.");
                }

                cambio(propiedad);
                serializado.ApplyModifiedPropertiesWithoutUndo();
            }
        }
    }
}
