# SeaWar_TFG

![Logo de SeaWar](SeaWar/LogoSeaWar.png)

Juego de combate naval desarrollado en **Unity** donde controlas un barco a través de un archipiélago con progresión de sur a norte, gestionando integridad del casco, munición, economía, armamento pesado guiado y apoyo táctico.

## Características principales

- **Progresión de mapa:** cuenca inicial, canal/paso central, archipiélago de islotes y bahía del jefe.
- **Física y control:** navegación con `Rigidbody` (`WASD` / flechas), escalado de rendimiento por daño y mejora de propulsión.
- **Combate y proyectiles:**
  - Cañones principales mediante `CannonShooter` integrado con `Projectile_Manager` (con control de munición, inercia y cadencia).
  - Sistema de misiles guiados de carga fija (**6 unidades por partida, sin recarga**) con cámara dedicada conmutable, retícula central, audio de lanzamiento con variación de tono y detonación en barcos, terreno/obstáculos y cota de agua (sin depender de *collider* en el *shader* del mar).
- **Economía y tienda:** recolección de monedas (`CoinWallet`) y compra de packs de munición y mejoras de propulsión (`ShopManager`).
- **IA táctica:**
  - **Enemigos estándar:** patrulla y combate (`EnemyShipController`), con cadencia de disparo ajustable por barco/prefab.
  - **Jefe:** busca cobertura tras barcos enemigos cercanos y huye si el jugador se aproxima en exceso o queda sin escolta (`BossCoverAI`).
  - **Aliado:** espera en su zona hasta que el jugador entra en el radio de activación, acompaña en formación paralela y ataca a enemigos cercanos (`AllyEscortAI`).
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
4. Si el misil impacta en un barco, terreno o por debajo de la cota configurada del agua (`waterHeight`), detona aplicando daño en área en la capa enemiga.

## Estructura de scripts principales

- `Assets/Scripts/Player/ShipController.cs` — Movimiento y timón del jugador (incluye multiplicador de propulsión de tienda).
- `Assets/Scripts/Combat/CannonShooter.cs` — Gestión de disparo, cooldown, inercia y munición.
- `Assets/Scripts/Combat/MissileLauncher.cs` — Cámara de apuntado conmutable (`Q`), lanzamiento (`F`), carga fija de 6 misiles y audio de lanzamiento.
- `Assets/Scripts/Combat/GuidedMissile.cs` — Guía hacia el punto fijado, umbral anti-órbita, detonación por colisión/trigger y corte por altura de agua.
- `Assets/Scripts/Economy/CoinWallet.cs` — Saldo de monedas y eventos de cambio.
- `Assets/Scripts/Economy/ShopManager.cs` — Tienda (munición y propulsión) y pausa asociada.
- `Assets/Enemies/BossCoverAI.cs` — Comportamiento de cobertura y huida del jefe.
- `Assets/Aliados/AllyEscortAI.cs` — Espera en zona, escolta y ataque del aliado.
- `Assets/Scripts/UI/ShipHealthBar.cs` — Barra de vida flotante vinculada a `ShipStats`.

## Configuración rápida en Unity

1. Verifica que el barco del jugador tenga `ShipStats` (`isPlayer = true`), `Rigidbody` (con restricciones de eje/rotación acordes al plano de agua), `CoinWallet`, `CannonShooter` y `MissileLauncher`.
2. En **`MissileLauncher`**, asigna `shipCamera`, `missileAimCamera`, `missileFirePoint`, `missilePrefab`, `aimMask`, `missileCameraAim`, `aimReticleUI`, `launchAudioSource` y `missileLaunchClip` (evita `AudioListener` duplicados entre cámaras).
3. En **`GuidedMissile`**, ajusta `waterHeight` a la `Y` real del *shader* de agua, `armDelay` para evitar autodetonación al salir y `damageMask` a la capa de enemigos (`EnemyShip`).
4. En **Enemigos**, asigna la capa `EnemyShip` a raíz y colliders relevantes, verifica `ShipStats` (`isPlayer = false`) y ajusta `fireCooldown` en el Inspector de cada barco/prefab para regular su cadencia.
5. En **Aliados**, asigna `Rigidbody`, `playerTarget` y `CannonShooter` (`requirePlayerInput = false` y `useAmmoLimit = false` se aplican por código), y ajusta `waitUntilPlayerArrives` / `activationRadius`.
6. En el **Jefe**, desactiva `EnemyShipController` si usas `BossCoverAI` para evitar conflictos de torque/fuerza sobre el `Rigidbody`.
7. En **Tienda**, vincula `ShopManager` con `CoinWallet`, `CannonShooter` y `ShipController` (como `playerMovementScript`).