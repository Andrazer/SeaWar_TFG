# SeaWar_TFG

![Mapa de SeaWar](SeaWar_TFG\SeaWar\LogoSeaWar.png)

Juego de combate naval desarrollado en **Unity** donde controlas un barco a través de un archipiélago con progresión de sur a norte, gestionando integridad del casco, munición, economía y apoyo táctico.

## Características principales

- **Progresión de mapa:** cuenca inicial, canal/paso central, archipiélago de islotes y bahía del jefe.
- **Física y control:** navegación con `Rigidbody` (`WASD` / flechas), escalado de rendimiento por daño y mejora de propulsión.
- **Combate y proyectiles:** disparo mediante `CannonShooter` integrado con `Projectile_Manager` (con control de munición y cadencia).
- **Economía y tienda:** recolección de monedas (`CoinWallet`) y compra de packs de munición y mejoras de propulsión (`ShopManager`).
- **IA táctica:**
  - **Enemigos estándar:** patrulla y combate (`EnemyShipController`).
  - **Jefe:** busca cobertura tras barcos enemigos cercanos y huye si el jugador se aproxima en exceso o queda sin escolta (`BossCoverAI`).
  - **Aliado:** espera en su zona hasta que el jugador entra en el radio de activación, acompaña en formación paralela y ataca a enemigos cercanos (`AllyEscortAI`).
- **HUD y feedback:** radar, barras de salud flotantes por embarcación (`ShipHealthBar`), HUD del jefe y gestión de flujo/pausa (`GameFlowManager`).

## Controles

| Acción | Entrada |
| :--- | :--- |
| Avanzar / retroceder | `W` / `S` o `↑` / `↓` |
| Girar (timón) | `A` / `D` o `←` / `→` |
| Disparar cañones | `Barra espaciadora` |
| Pausa / salir | `Esc` |

## Estructura de scripts principales

- `Assets/Scripts/Player/ShipController.cs` — Movimiento y timón del jugador (incluye multiplicador de propulsión de tienda).
- `Assets/Scripts/Combat/CannonShooter.cs` — Gestión de disparo, cooldown, inercia y munición.
- `Assets/Scripts/Economy/CoinWallet.cs` — Saldo de monedas y eventos de cambio.
- `Assets/Scripts/Economy/ShopManager.cs` — Tienda (munición y propulsión) y pausa asociada.
- `Assets/Enemies/BossCoverAI.cs` — Comportamiento de cobertura y huida del jefe.
- `Assets/Aliados/AllyEscortAI.cs` — Espera en zona, escolta y ataque del aliado.
- `Assets/Scripts/UI/ShipHealthBar.cs` — Barra de vida flotante vinculada a `ShipStats`.

## Configuración rápida en Unity

1. Verifica que el barco del jugador tenga `ShipStats` (`isPlayer = true`), `Rigidbody` (con restricciones de eje/rotación acordes al plano de agua), `CoinWallet` y `CannonShooter`.
2. En **Aliados**, asigna `Rigidbody`, `playerTarget` y `CannonShooter` (`requirePlayerInput = false` y `useAmmoLimit = false` se aplican por código), y ajusta `waitUntilPlayerArrives` / `activationRadius`.
3. En el **Jefe**, desactiva `EnemyShipController` si usas `BossCoverAI` para evitar conflictos de torque/fuerza sobre el `Rigidbody`.
4. En **Tienda**, vincula `ShopManager` con `CoinWallet`, `CannonShooter` y `ShipController` (como `playerMovementScript`).
