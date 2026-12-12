# FICCT GAME — Simulador de Evacuación ante Emergencia

Simulador en primera persona desarrollado en **Unity 6 (`6000.6.7f1`)** con **Universal Render Pipeline (URP)**, **Input System**, **AI Navigation (NavMesh)** y **TextMeshPro**. El jugador debe actuar durante un incendio dentro del edificio, rescatar personas atrapadas y llegar a la zona segura antes de que se agote el tiempo o pierda toda su vida.

- **Escena principal:** `Assets/Scenes/escenario.unity`
- **Carpeta de scripts:** `Assets/Scrips/`
- **Prefab de NPC:** `Assets/Prefabs/Persona.prefab`

---

## Controles

| Acción | Tecla / Entrada | Descripción | Implementado en |
| :--- | :--- | :--- | :--- |
| **Moverse** | `W` `A` `S` `D` o Flechas (o Stick izquierdo) | Desplazamiento horizontal en primera persona | `Assets/Scrips/ControladorfirstPerson.cs` + `Assets/InputSystem_Actions.inputactions` |
| **Mirar** | Ratón | Rotación horizontal del jugador y vertical de la cámara | `Assets/Scrips/ControladorfirstPerson.cs` + `Assets/InputSystem_Actions.inputactions` |
| **Correr** | `Shift Izquierdo` | Aumenta la velocidad de desplazamiento (`velocidadCorrer`) | `Assets/Scrips/ControladorfirstPerson.cs` + `Assets/InputSystem_Actions.inputactions` |
| **Saltar** | `Espacio` | Salta si el personaje está en el suelo | `Assets/Scrips/ControladorfirstPerson.cs` |
| **Interactuar** | `E` | Abre/cierra puertas dobles y rescata personas atrapadas | `Assets/Scrips/InteractorJugador.cs` |
| **Iniciar simulacro** | `Enter` | Comienza el simulacro desde el panel inicial | `Assets/Scrips/ControladorSimulacro.cs` |
| **Reiniciar escena** | `R` | Recarga la escena actual tras ganar o perder | `Assets/Scrips/ControladorSimulacro.cs`, `Assets/Scrips/emergencia/saludJugador.cs` |

---

## Misiones y Reglas del Simulacro

Al iniciar la partida, el simulacro permanece pausado en `PanelInicio` hasta presionar **`Enter`**. Una vez iniciado:

1. **Activa la alarma (`[ ] Activa la alarma`)**
   - A los `5` segundos de iniciar la escena, `GestorEmergencia` dispara la emergencia global: enciende los focos de fuego, activa las luces de alarma, inicia el humo ambiental y marca este objetivo como cumplido (`MarcarAlarmaActivada()`).
2. **Rescata atrapados (`[ ] Rescata atrapados (X/Y)`)**
   - El sistema cuenta automáticamente al inicio cuántas personas tienen `estaEncerrada == true`.
   - Acércate a cada persona atrapada y presiona **`E`** para liberarla: suma sus puntos (`puntosPorRescate`, por defecto `25`) al HUD y le permite evacuar hacia el punto de encuentro.
3. **Llega a la zona segura (`[ ] Llega a la zona segura`)**
   - Dirígete al área verde de **`punto de encuentro`** en el exterior antes de que el temporizador llegue a `0` (`tiempoLimite`, configurado en `100 s` en la escena) o de que la barra de vida llegue a `0`.

### Sistema de Puntaje
- **Base por evacuación exitosa:** `+100` puntos (`0` si falla por tiempo agotado o quemadura).
- **Rescates:** suma los `puntosPorRescate` de cada persona liberada.
- **Penalización por lentitud:** `-10` puntos si se gana superando `tiempoIdeal` (`50 s` en la escena).

---

## Dónde está implementado cada requerimiento

| Requerimiento / Mecánica | Script / Archivo | Clase y métodos clave | Objetos / Prefabs en escena |
| :--- | :--- | :--- | :--- |
| **Movimiento FPS y cámara** | `Assets/Scrips/ControladorfirstPerson.cs` | `ControladorfirstPerson`: `Mover()`, `Mirar()`, `Saltar()`, `Teletransportar()` | `Jugador` en `escenario.unity` |
| **Límites de seguridad del mapa** | `Assets/Scrips/limites.cs` | `LimiteEscenario`: `Update()` (teletransporta al inicio si sale de `Bounds`) | `Jugador` en `escenario.unity` |
| **Interacción por Raycast y prompt UI** | `Assets/Scrips/InteractorJugador.cs` | `InteractorJugador`: `Update()` (detecta `PersonaEvacuando` y `PuertaDoble` con tecla `E`) | `Jugador` + texto de interacción en `HUD` |
| **Puertas dobles y bloqueo de NavMesh** | `Assets/Scrips/PuertaDoble.cs` | `PuertaDoble`: `AlternarPuerta()`, `Desbloquear()`, `ObtenerTextoAccion()` | Prefabs de puertas en `escenario.unity` |
| **Flujo del simulacro, HUD, objetivos y puntaje** | `Assets/Scrips/ControladorSimulacro.cs` | `ControladorSimulacro`: `Start()`, `IniciarSimulacro()`, `MarcarAlarmaActivada()`, `RegistrarRescate()`, `ActualizarTextoPuntos()`, `ActualizarTextoObjetivos()`, `LlegarAZonaSegura()`, `TerminarSimulacro()` | `HUD` (`TextoTiempo`, `TextoObjetivos`, `TextoPuntos`, `PanelInicio`, `mensaje final`, `TextoResumen`) |
| **Inicio automático de emergencia** | `Assets/Scrips/emergencia/gestorEmergencia.cs` | `GestorEmergencia`: `Start()`, `IniciarEmergencia()` (`UnityEvent alIniciarEmergencia`) | `Gestor Emergencia` en `escenario.unity` |
| **Focos de fuego, crecimiento y daño** | `Assets/Scrips/emergencia/Fuego.cs` | `Fuego`: `Encender()`, `OnEmergenciaGlobal`, `RutinaEncendido()`, `OnTriggerEnter/Exit` | Prefab `fuego_1.prefab` e instancias en `escenario.unity` |
| **Salud del jugador, quemadura y derrota** | `Assets/Scrips/emergencia/saludJugador.cs` | `SaludJugador`: `Prender()`, `MostrarQuemadura()`, `Perder()` | `Jugador` + `Barra vida` y `Pantalla Roja` en `HUD` |
| **Luces de alarma parpadeantes** | `Assets/Scrips/emergencia/LucesAlarma.cs` | `LucesAlarma`: `Activar()`, `Update()` | Prefab `Luces Alarma.prefab` en `escenario.unity` |
| **Humo ambiental (niebla progresiva)** | `Assets/Scrips/emergencia/HumoAmbiente.cs` | `HumoAmbiente`: `Activar()`, `Update()` (`RenderSettings.fogDensity`) | `HumoAmbiente` en `escenario.unity` |
| **NPCs evacuando, rescate y etiqueta 3D** | `Assets/Scrips/emergencia/Persona_Evacuando.cs` | `PersonaEvacuando`: `Evacuar()`, `Rescatar()`, `AnimarPuntosRescate()`, `ActualizarEtiquetaCabeza()`, `LateUpdate()` | `Assets/Prefabs/Persona.prefab` (hijo `TextoPuntos`) |
| **Detección de zona segura** | `Assets/Scrips/Zonasegura.cs` | `ZonaSegura`: `OnTriggerEnter()`, `OnTriggerStay()`, `VerificarJugador()` | `punto de encuentro` (`BoxCollider` trigger) en `escenario.unity` |
