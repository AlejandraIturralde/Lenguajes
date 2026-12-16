<div align="center">

# 🎮 Aventura 2D

### Videojuego de plataformas en Unity

Salta entre plataformas, esquiva obstáculos y recoge objetos mientras avanzas hacia la bandera.

**`Unity` · `C#` · `Plataformas 2D` · `Pixel art`**

[Presentación](#presentación) · [Galería](#galería) · [Ejecución](#ejecución) · [Aprendizajes](#aprendizajes)

</div>

---

## Presentación

**Aventura 2D** es un proyecto académico de **Lenguajes de Programación**. El jugador recorre un escenario de plataformas con enemigos, pinchos y zonas de agua. Durante la partida, la interfaz muestra el puntaje y las vidas disponibles.

| Materia | Periodo | Estado |
|:---:|:---:|:---:|
| Lenguajes de Programación | 2026-2 | Completado |

| Mecánica | Descripción |
|---|---|
| **Movimiento y salto** | El personaje se desplaza y salta para recorrer el nivel. |
| **Plataformas y obstáculos** | El recorrido combina plataformas, enemigos y zonas peligrosas. |
| **Objetos recolectables** | Al recoger objetos, se actualiza el puntaje de la partida. |
| **Sistema de vidas** | Los corazones muestran cuánta vida le queda al personaje. |
| **Cámara de seguimiento** | La cámara acompaña al jugador durante el recorrido. |
| **Fin de la partida** | La pantalla *Game Over* permite volver a intentarlo o salir. |

## Galería

<div align="center">

### El comienzo de la aventura

El nivel empieza con cero puntos y muestra los corazones en la parte superior. Desde aquí comienza el recorrido entre plataformas y objetos recolectables.

<a href="screenshots/inicio-nivel.png">
  <img src="screenshots/inicio-nivel.png" alt="Inicio del nivel con el personaje, plataformas, cero puntos y tres corazones" width="850">
</a>

*Pulsa sobre una captura para verla en tamaño completo.*

</div>

### Saltos y progreso

<table>
  <tr>
    <th width="50%" align="center">Saltar entre plataformas</th>
    <th width="50%" align="center">Consultar puntos y vidas</th>
  </tr>
  <tr>
    <td align="center">
      <a href="screenshots/salto-y-obstaculos.png">
        <img src="screenshots/salto-y-obstaculos.png" alt="Personaje saltando sobre un tramo con pinchos, plataformas y objetos recolectables" width="420">
      </a>
      <br><br>
      <sub>El jugador elige dónde saltar para evitar los peligros del escenario.</sub>
    </td>
    <td align="center">
      <a href="screenshots/plataformas-y-vidas.png">
        <img src="screenshots/plataformas-y-vidas.png" alt="Personaje sobre una plataforma con 40 puntos y cinco corazones visibles" width="420">
      </a>
      <br><br>
      <sub>El puntaje y los corazones se pueden consultar mientras se juega.</sub>
    </td>
  </tr>
</table>

### Meta y reinicio

<table>
  <tr>
    <th width="50%" align="center">Camino hacia la bandera</th>
    <th width="50%" align="center">Game Over</th>
  </tr>
  <tr>
    <td align="center">
      <a href="screenshots/ruta-hacia-la-meta.png">
        <img src="screenshots/ruta-hacia-la-meta.png" alt="Tramo final del nivel con el personaje, 90 puntos y la bandera a la derecha" width="420">
      </a>
      <br><br>
      <sub>La bandera señala la meta del recorrido.</sub>
    </td>
    <td align="center">
      <a href="screenshots/game-over.png">
        <img src="screenshots/game-over.png" alt="Pantalla de fin de partida con opciones para reiniciar y salir" width="420">
      </a>
      <br><br>
      <sub>Al terminar la partida, puedes reiniciar el nivel o salir.</sub>
    </td>
  </tr>
</table>

---

## Tecnologías

| Tecnología | Uso |
|---|---|
| **Unity** | Construcción de escenas, plataformas, colisiones e interfaz. |
| **C#** | Movimiento, comportamiento de los enemigos y gestión de la partida. |
| **TextMesh Pro** | Texto del puntaje en la interfaz. |
| **Sprites 2D** | Personaje, escenario, enemigos y objetos recolectables. |
| **Git y GitHub** | Control de versiones y documentación. |

## Ejecución

1. Clona el repositorio:

   ```bash
   git clone https://github.com/AlejandraIturralde/Lenguajes.git
   cd Lenguajes
   ```

2. En **Unity Hub**, agrega la carpeta que contiene `Assets/`, `Packages/` y `ProjectSettings/`.
3. Abre el proyecto con la versión del editor indicada en `ProjectSettings/ProjectVersion.txt`.
4. Espera a que Unity importe los recursos. Abre la escena jugable desde la ventana **Project** y pulsa **Play ▶**.

## Organización del proyecto

| Archivo o carpeta | Responsabilidad |
|---|---|
| `Assets/Scripts/PlayerController.cs` | Control del personaje. |
| `Assets/Scripts/SeguimientoCamara.cs` | Seguimiento del jugador. |
| `Assets/Scripts/Collectible.cs` | Recolección de objetos. |
| `Assets/Scripts/GameManager.cs` | Estado de la partida, puntaje y vidas. |
| `Assets/Scripts/Comun/HUDJuego.cs` | Actualización de los indicadores visibles durante la partida. |
| `Assets/Scripts/Alejandra/` | Scripts de enemigos, plataformas móviles, límite de caída y meta. |
| `screenshots/` | Capturas de la galería. |

## Aprendizajes

- **Habilidades desarrolladas.** Aprendí a programar comportamientos en C# y a conectar el movimiento, las colisiones y la interfaz dentro de una escena de Unity.
- **Qué funcionó bien.** Mantener el puntaje y las vidas en el gestor de la partida permitió actualizar los indicadores cuando cambian sus valores.
- **Qué se podría mejorar.** Agregaría una pantalla de controles y ajustaría la dificultad de los saltos según la distancia entre plataformas.
- **Conceptos aplicados.** Componentes de Unity, eventos, colisiones, estado de la partida y programación orientada a objetos.

## Métricas de progreso

| Indicador | Valor |
|---|---|
| Commits totales | 8 |
| Issues cerrados / PRs fusionados | 0/0 |
| Cobertura de pruebas | No medida |
| Última actualización | 2026-12-03 |

## Equipo de trabajo

- [Alejandra Iturralde](https://github.com/AlejandraIturralde)
- [Agregar integrantes si corresponde]

---

<div align="center">

**🎮 Aventura 2D · Portafolio académico**

[Ver portafolio](https://alejandraiturralde.github.io/)

</div>
