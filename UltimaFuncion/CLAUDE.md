# Última Función

Battle royale offline para Android, en Unity con URP y C#. El dueño del proyecto no programa:
hacer todo lo posible por código, hablarle siempre en español y con pasos cortos.

El estado de cada etapa está en `PROGRESO.md`. Leerlo antes de empezar y actualizarlo al terminar.

## Idea del juego

- Tercera persona, low poly, pantalla horizontal.
- 1 jugador contra 15 bots, partidas de 5 minutos. Gana el último en pie.
- Parque de diversiones abandonado, de noche, con 6 sectores: Entrada, Rueda Gigante, Montaña Rusa,
  Casa del Terror, Autitos Chocadores y Carpa Central.
- Los sectores se apagan de a uno. Se avisa 20 segundos antes con luces titilando, sonido y minimapa.
  Estar en un sector apagado quita vida cada vez más rápido. El último sector se elige al azar en cada partida.
- 4 armas inventadas: pistola de clavos, escopeta de confeti, rifle de feria y lanzador de fuegos artificiales.
- Cofres con armas, munición, botiquines y escudo.
- Sin sangre. Nombres, personajes, mapa e interfaz originales, sin copiar otros juegos.

## Reglas técnicas

- No cambiar la versión de Unity. Revisar el proyecto y los paquetes antes de tocar nada.
- Input System: controles táctiles, y teclado y mouse para probar en la PC.
- Escenas, prefabs y materiales se crean con scripts de Editor desde el menú "Ultima Funcion".
  Tienen que poder ejecutarse varias veces sin duplicar objetos.
- Formas simples de Unity como arte provisorio, fáciles de reemplazar.
- Datos de armas, bots y sectores en ScriptableObjects.
- Objetivo: 30 FPS estables en celulares de gama baja. Object pooling, pocas luces en tiempo real, sombras limitadas.
- La lógica del juego va separada de los controles y la interfaz, para poder sumar online más adelante.
- Sin paquetes pagos, anuncios, compras ni online todavía.
- Git con `.gitignore` de Unity y un commit al terminar cada etapa.

## Etapas

1. Mapa de prueba, movimiento, cámara, apuntar, disparar, recargar y 3 blancos con vida. Controles táctiles.
2. Las 4 armas, cofres, inventario, botiquines y escudo.
3. Bots que patrullan, buscan cofres, pelean, se curan y escapan de los sectores apagados. Con errores humanos y 3 dificultades.
4. Mapa completo con los 6 sectores, apagones y minimapa.
5. Partida completa: menú, inicio, contador de vivos, victoria, derrota y revancha.
6. Sonido, efectos, vibración, animaciones y optimización.
7. Monedas, misiones diarias y skins, sin ventajas para nadie.
8. APK para probar en el celular.

## Forma de trabajo

- Una sola etapa por vez. Al terminarla, revisar que no haya errores de compilación.
  Si no se puede comprobar, decirlo y pedir lo que muestra la consola de Unity.
- Después explicar exactamente qué tocar en Unity, cómo probarlo y qué se debería ver. Esperar el OK antes de seguir.
- No decir que algo funciona si no se probó.

## Cómo está organizado

Todo lo propio está en `Assets/UltimaFuncion`:

| Carpeta | Qué tiene | De quién depende |
|---|---|---|
| `Codigo/Nucleo` | Reglas puras en C#: vida, munición, recarga. No usa Unity. | De nadie |
| `Codigo/Juego` | Personajes, armas, blancos, efectos y ScriptableObjects | Nucleo |
| `Codigo/Controles` | Táctil, teclado, mouse y cámara | Juego |
| `Codigo/Interfaz` | Lo que se ve en pantalla. Solo lee, no cambia el juego | Nucleo, Juego |
| `Editor` | Menú "Ultima Funcion" | Todos |
| `Pruebas` | Pruebas automáticas de Nucleo | Nucleo |
| `Generado` | Lo que crea el menú. No editar a mano, salvo `Generado/Datos` | |

- Un personaje obedece `OrdenesPersonaje`, que vienen de un `IFuenteDeOrdenes`. Hoy es `JugadorLocal`;
  los bots y la red tienen que usar la misma puerta, sin lógica aparte.
- El menú rehace la escena, los prefabs y los materiales, pero nunca pisa los valores de `Generado/Datos`.
- Clases, carpetas y objetos en español, sin tildes ni eñes en nombres de archivos e identificadores.

## Comprobar sin abrir Unity

Desde esta carpeta:

```bash
dotnet test Herramientas/PruebasNucleo                                    # reglas de Nucleo
python3 Herramientas/crear_metas.py                                       # .meta de los archivos nuevos
Herramientas/bajar_librerias_unity.sh 6000.3.31f1 /tmp/unity              # una sola vez, unos 6 GB
python3 Herramientas/comprobar_codigo.py --unity /tmp/unity/6000.3.31f1/opt/unity/Editor/Data
```

Esto encuentra errores de compilación y de reglas. No reemplaza probar el juego dentro de Unity.
