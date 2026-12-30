using UltimaFuncion.Controles;
using UltimaFuncion.Interfaz;
using UltimaFuncion.Juego;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace UltimaFuncion.EditorHerramientas
{
    /// <summary>Arma la interfaz y los controles táctiles en la escena abierta.</summary>
    internal static class FabricaDeInterfaz
    {
        private const string Ayuda =
            "PC: WASD mover · Shift correr · Espacio saltar\n" +
            "Mouse mirar · Clic izquierdo disparar · Clic derecho apuntar · R recargar\n" +
            "T mostrar u ocultar controles táctiles · Esc soltar el mouse";

        private static readonly Vector2 Centro = new Vector2(0.5f, 0.5f);

        public static void CrearSistemaDeEventos()
        {
            // El módulo carga solo sus acciones por defecto al empezar.
            new GameObject("Sistema de eventos", typeof(EventSystem), typeof(InputSystemUIInputModule));
        }

        public static void CrearHud(TiradorPersonaje tirador)
        {
            RectTransform zona = CrearLienzo("Interfaz", 0, conToques: false);
            var hud = zona.parent.gameObject.AddComponent<HudArma>();

            CrearCruz("Cruz", zona, Color.white, 14f, 0f);
            GameObject acierto = CrearCruz("Marca de acierto", zona, new Color(1f, 0.35f, 0.25f), 20f, 45f);

            Text nombre = CrearTexto("Nombre del arma", zona, string.Empty, 30, TextAnchor.LowerCenter);
            Ubicar(nombre.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 120f), new Vector2(500f, 40f));
            Text municion = CrearTexto("Municion", zona, string.Empty, 56, TextAnchor.LowerCenter);
            Ubicar(municion.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 65f), new Vector2(500f, 70f));

            Image recarga = CrearImagen("Recarga", zona, new Color(0f, 0f, 0f, 0.6f), null);
            Ubicar(recarga.rectTransform, Centro, new Vector2(0f, -110f), new Vector2(260f, 18f));
            Image barra = CrearImagen("Barra", recarga.transform, new Color(1f, 0.8f, 0.3f), null);
            Estirar(barra.rectTransform, Vector2.zero, Vector2.one);
            Text recargando = CrearTexto("Texto", recarga.transform, "Recargando", 24, TextAnchor.MiddleCenter);
            Ubicar(recargando.rectTransform, Centro, new Vector2(0f, -28f), new Vector2(300f, 34f));

            Text fps = CrearTexto("FPS", zona, "-- FPS", 28, TextAnchor.UpperLeft);
            Ubicar(fps.rectTransform, new Vector2(0f, 1f), new Vector2(120f, -40f), new Vector2(200f, 40f));
            Utiles.Asignar(fps.gameObject.AddComponent<ContadorFps>(), "texto", fps);

            Text ayuda = CrearTexto("Ayuda para PC", zona, Ayuda, 22, TextAnchor.UpperLeft);
            Ubicar(ayuda.rectTransform, new Vector2(0f, 1f), new Vector2(470f, -115f), new Vector2(900f, 100f));

            Utiles.Asignar(hud, "tirador", tirador);
            Utiles.Asignar(hud, "textoNombre", nombre);
            Utiles.Asignar(hud, "textoMunicion", municion);
            Utiles.Asignar(hud, "panelRecarga", recarga.gameObject);
            Utiles.Asignar(hud, "barraRecarga", barra.rectTransform);
            Utiles.Asignar(hud, "marcaAcierto", acierto);
        }

        public static ControlesTactiles CrearControlesTactiles()
        {
            RectTransform zona = CrearLienzo("Controles tactiles", 1, conToques: true);
            var controles = zona.parent.gameObject.AddComponent<ControlesTactiles>();

            // El orden importa: lo último queda arriba y recibe primero el toque.
            RectTransform areaMirada = CrearZona("Zona de mirada", zona, new Vector2(0.4f, 0f), Vector2.one);
            var mirada = areaMirada.gameObject.AddComponent<ZonaDeMirada>();

            PalancaTactil palanca = CrearPalanca(zona);
            BotonTactil disparar = CrearBoton("Disparar", zona, new Vector2(-210f, 230f), 230f, 30, esLlave: false);
            BotonTactil apuntar = CrearBoton("Apuntar", zona, new Vector2(-435f, 335f), 150f, 24, esLlave: true);
            BotonTactil saltar = CrearBoton("Saltar", zona, new Vector2(-425f, 130f), 140f, 24, esLlave: false);
            BotonTactil recargar = CrearBoton("Recargar", zona, new Vector2(-230f, 455f), 135f, 22, esLlave: false);
            var miradaDelDisparo = disparar.gameObject.AddComponent<ZonaDeMirada>();

            Utiles.Asignar(controles, "panel", zona.gameObject);
            Utiles.Asignar(controles, "palanca", palanca);
            Utiles.Asignar(controles, "zonaDeMirada", mirada);
            Utiles.Asignar(controles, "miradaDelDisparo", miradaDelDisparo);
            Utiles.Asignar(controles, "botonDisparar", disparar);
            Utiles.Asignar(controles, "botonApuntar", apuntar);
            Utiles.Asignar(controles, "botonRecargar", recargar);
            Utiles.Asignar(controles, "botonSaltar", saltar);
            return controles;
        }

        private static PalancaTactil CrearPalanca(Transform padre)
        {
            RectTransform area = CrearZona("Palanca", padre, Vector2.zero, new Vector2(0.4f, 0.8f));
            var palanca = area.gameObject.AddComponent<PalancaTactil>();

            Image fondo = CrearImagen("Fondo", area, new Color(1f, 1f, 1f, 0.4f), Utiles.Cargar<Sprite>(Rutas.TexturaAnillo));
            Ubicar(fondo.rectTransform, Vector2.zero, new Vector2(260f, 240f), new Vector2(300f, 300f));
            Image perilla = CrearImagen("Perilla", fondo.transform, new Color(1f, 1f, 1f, 0.6f), Utiles.Cargar<Sprite>(Rutas.TexturaCirculo));
            Ubicar(perilla.rectTransform, Centro, Vector2.zero, new Vector2(130f, 130f));

            Utiles.Asignar(palanca, "fondo", fondo.rectTransform);
            Utiles.Asignar(palanca, "perilla", perilla.rectTransform);
            return palanca;
        }

        private static BotonTactil CrearBoton(string nombre, Transform padre, Vector2 posicion, float tamanio, int letra, bool esLlave)
        {
            Image imagen = CrearImagen(nombre, padre, new Color(1f, 1f, 1f, 0.35f), Utiles.Cargar<Sprite>(Rutas.TexturaCirculo));
            imagen.raycastTarget = true;
            Ubicar(imagen.rectTransform, new Vector2(1f, 0f), posicion, new Vector2(tamanio, tamanio));

            Text texto = CrearTexto("Texto", imagen.transform, nombre, letra, TextAnchor.MiddleCenter);
            Estirar(texto.rectTransform, Vector2.zero, Vector2.one);

            var boton = imagen.gameObject.AddComponent<BotonTactil>();
            Utiles.Asignar(boton, "imagen", imagen);
            Utiles.Asignar(boton, "esLlave", esLlave);
            return boton;
        }

        private static RectTransform CrearLienzo(string nombre, int orden, bool conToques)
        {
            var objeto = new GameObject(nombre, typeof(Canvas), typeof(CanvasScaler));
            var lienzo = objeto.GetComponent<Canvas>();
            lienzo.renderMode = RenderMode.ScreenSpaceOverlay;
            lienzo.sortingOrder = orden;

            var escala = objeto.GetComponent<CanvasScaler>();
            escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            escala.referenceResolution = new Vector2(1920f, 1080f);
            escala.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            escala.matchWidthOrHeight = 1f;

            if (conToques)
            {
                objeto.AddComponent<GraphicRaycaster>();
            }

            RectTransform zona = CrearRect("Area segura", objeto.transform);
            Estirar(zona, Vector2.zero, Vector2.one);
            zona.gameObject.AddComponent<AreaSegura>();
            return zona;
        }

        private static RectTransform CrearZona(string nombre, Transform padre, Vector2 minimo, Vector2 maximo)
        {
            RectTransform rect = CrearRect(nombre, padre);
            Estirar(rect, minimo, maximo);
            rect.gameObject.AddComponent<ZonaInvisible>();
            return rect;
        }

        private static GameObject CrearCruz(string nombre, Transform padre, Color color, float separacion, float giro)
        {
            RectTransform cruz = CrearRect(nombre, padre);
            Ubicar(cruz, Centro, Vector2.zero, Vector2.zero);
            for (int i = 0; i < 4; i++)
            {
                Quaternion lado = Quaternion.Euler(0f, 0f, 90f * i);
                Image linea = CrearImagen("Linea " + (i + 1), cruz, color, null);
                Ubicar(linea.rectTransform, Centro, lado * new Vector3(0f, separacion, 0f), new Vector2(4f, 16f));
                linea.rectTransform.localRotation = lado;
            }

            cruz.localRotation = Quaternion.Euler(0f, 0f, giro);
            return cruz.gameObject;
        }

        private static Image CrearImagen(string nombre, Transform padre, Color color, Sprite dibujo)
        {
            var imagen = CrearRect(nombre, padre).gameObject.AddComponent<Image>();
            imagen.sprite = dibujo;
            imagen.color = color;
            imagen.raycastTarget = false;
            return imagen;
        }

        private static Text CrearTexto(string nombre, Transform padre, string contenido, int tamanio, TextAnchor alineacion)
        {
            var texto = CrearRect(nombre, padre).gameObject.AddComponent<Text>();
            texto.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            texto.fontSize = tamanio;
            texto.fontStyle = FontStyle.Bold;
            texto.alignment = alineacion;
            texto.horizontalOverflow = HorizontalWrapMode.Overflow;
            texto.verticalOverflow = VerticalWrapMode.Overflow;
            texto.color = Color.white;
            texto.raycastTarget = false;
            texto.text = contenido;

            var sombra = texto.gameObject.AddComponent<Shadow>();
            sombra.effectColor = new Color(0f, 0f, 0f, 0.8f);
            sombra.effectDistance = new Vector2(2f, -2f);
            return texto;
        }

        private static RectTransform CrearRect(string nombre, Transform padre)
        {
            var rect = (RectTransform)new GameObject(nombre, typeof(RectTransform)).transform;
            rect.SetParent(padre, false);
            return rect;
        }

        private static void Ubicar(RectTransform rect, Vector2 ancla, Vector2 posicion, Vector2 tamanio)
        {
            rect.anchorMin = ancla;
            rect.anchorMax = ancla;
            rect.pivot = Centro;
            rect.sizeDelta = tamanio;
            rect.anchoredPosition = posicion;
        }

        private static void Estirar(RectTransform rect, Vector2 minimo, Vector2 maximo)
        {
            rect.anchorMin = minimo;
            rect.anchorMax = maximo;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}
