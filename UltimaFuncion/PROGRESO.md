# Progreso de Última Función

| Etapa | Estado |
|---|---|
| 1. Mapa de prueba, movimiento, disparo y controles táctiles | Código terminado. Falta probarlo en Unity |
| 2. Armas, cofres, inventario, botiquines y escudo | Pendiente |
| 3. Bots | Pendiente |
| 4. Mapa completo, apagones y minimapa | Pendiente |
| 5. Partida completa | Pendiente |
| 6. Sonido, efectos, vibración, animaciones y optimización | Pendiente |
| 7. Monedas, misiones diarias y skins | Pendiente |
| 8. APK | Pendiente |

## Etapa 1

**Base del proyecto.** En el repositorio no había un proyecto de Unity, así que se creó uno a partir de la plantilla
oficial "Universal 3D" de Unity 6.3 LTS (6000.3.31f1). Paquetes: URP 17.3.0, Input System 1.20.2, Unity UI 2.0.0 y
Test Framework 1.6.0.

**Qué incluye**

- Mapa de prueba nocturno de 60 x 60 metros con obstáculos, rampa, puesto, boletería y calesita.
- Caminar, correr, saltar, cámara al hombro que no atraviesa paredes, apuntar con zoom.
- Pistola de clavos: 12 en el cargador, 60 de reserva, recarga de 1,4 segundos.
- 3 blancos con 100 de vida, a unos 12, 22 y 36 metros. Se caen y vuelven a los 3 segundos.
- Controles táctiles (palanca, mirada y 4 botones) y teclado con mouse.
- Menú "Ultima Funcion" para crear el mapa y comprobar el proyecto.

**Qué se comprobó**

- [x] Compila sin errores ni avisos contra las librerías de Unity 6000.3.31f1 y 6000.7.1f1, para editor y para celular.
- [x] Pasan las 24 pruebas automáticas de vida, cadencia y recarga.

**Qué falta comprobar en Unity**

- [ ] El menú crea el mapa sin errores en la consola.
- [ ] Movimiento, cámara, disparo y blancos con teclado y mouse.
- [ ] Controles táctiles en el simulador de Unity.
- [ ] Rendimiento en un celular (etapas 6 y 8).
