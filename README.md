# SeaWar_TFG

![Logo de SeaWar](SeaWar/LogoSeaWar.png)

Juego de combate naval desarrollado en **Unity** donde controlas un barco a través de un archipiélago con progresión de sur a norte, gestionando integridad del casco, munición, economía, armamento pesado guiado y apoyo táctico.

## Características principales

- **Progresión de mapa:** cuenca inicial, canal/paso central, archipiélago de islotes y bahía del jefe.
- **Física y control:** navegación con `Rigidbody` (`WASD` / flechas), escalado de rendimiento por daño y mejora de propulsión.
- **Combate y proyectiles:**
  - Cañones principales mediante `CannonShooter` integrado con `Projectile_Manager` (con control de munición, inercia y cadencia).
  - Sistema de misiles guiados de carga fija (**6 unidades por partida, sin recarga**) con cámara dedicada conmutable, retícula central, audio de lanzamiento con variación de tono y detonación en barcos.
- **Economía y tienda:** recolección de monedas (`CoinWallet`) y compra de packs de munición, reparación del casco y mejoras de propulsión (`ShopManager`).
- **IA táctica:**
  - **Enemigos estándar y aliado:** patrulla, seguimiento y combate unificados mediante `EnemyShipController` y `AllyShipController`, con cadencia (`fireCooldown`) y distancia de disparo (`fireRange`) ajustables por barco/prefab.
  - **Jefe:** reutiliza `EnemyShipController` sin componente de disparo (`CannonShooter` ausente o desactivado), manteniendo navegación y presencia en la bahía sin script dedicado.
- **HUD y feedback:** radar, retícula de puntería de misiles, barras de salud flotantes por embarcación (`ShipHealthBar`), HUD del jefe y gestión de flujo/pausa (`GameFlowManager`).

## Instalación y ejecución

1. Descarga el archivo `.zip` del proyecto.
2. Descomprímelo en una ruta local corta y sin caracteres especiales (por ejemplo, `D:\SeaWar_TFG`), evitando carpetas con sincronización automática activa si vas a abrir el editor.
3. Entra en la carpeta extraída y ejecuta `SeaWar.exe` (Windows).

## Controles e instrucciones de juego

| Acción | Entrada | Notas |
| :--- | :--- | :--- |
| Avanzar / retroceder | `W` / `S` o `↑` / `↓` | Navegación principal del barco |
| Girar (timón) | `A` / `D` o `←` / `→` | Control de rumbo |
| Disparar cañones | `Barra espaciadora` | Sujeto a munición y `fireCooldown` |
| Alternar cámara de misiles | `Q` | Entra/sale de la cámara de apuntado sin expulsarte tras disparar |
| Disparar misil guiado | `F` | Solo en modo apuntado; 6 cargas sin recarga y *cooldown* entre lanzamientos |
| Salir de cámara | `Q` | Sale del modo misiles si está activo |
| Pausa | `P` | Entrar / Salir del modo pausa, se muestra un resumen con los controles |
| Abrir / cerrar tienda | `T` | Pausa el juego y muestra el panel de mejoras/reparaciones |

### Flujo recomendado de partida
1. Avanza con los cañones principales (`Espacio`) gestionando munición, cobertura y compras en tienda.
2. Reserva los **6 misiles guiados** para objetivos prioritarios, agrupaciones o el jefe.
3. Pulsa `Q` para fijar objetivo con la cámara dedicada y `F` para lanzar; la cámara permanece activa hasta que vuelvas a pulsar `Q`.
4. Si el misil impacta en un barco enemigo que no sea el **Jefe**, detona aplicando daño total.

## Estructura de scripts principales

- `Assets/Scripts/Player/ShipController.cs` — Movimiento y timón del jugador (incluye multiplicador de propulsión de tienda).
- `Assets/Scripts/Combat/CannonShooter.cs` — Gestión de disparo, cooldown, inercia y munición.
- `Assets/Scripts/Combat/MissileLauncher.cs` — Cámara de apuntado conmutable (`Q`), lanzamiento (`F`), carga fija de 6 misiles y audio de lanzamiento.
- `Assets/Scripts/Combat/GuidedMissile.cs` — Guía hacia el punto fijado, umbral anti-órbita, detonación por colisión/trigger y corte por altura de agua.
- `Assets/Scripts/Economy/CoinWallet.cs` — Saldo de monedas y eventos de cambio.
- `Assets/Scripts/Economy/ShopManager.cs` — Tienda (munición, reparación y propulsión) y pausa asociada.
- `Assets/Enemies/EnemyShipController.cs` — Controlador unificado de navegación, patrulla y combate de buques enemigos (base del jefe sin shooter).
- `Assets/Aliados/AllyShipController.cs` — Controlador unificado de navegación, patrulla y combate de buques aliados.
- `Assets/Scripts/UI/ShipHealthBar.cs` — Barra de vida flotante vinculada a `ShipStats`.