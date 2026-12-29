# Machine Learning with MLAgents

## Agent behaviour script (SwordsmanAgent.cs)
This is the Agent script that configure the agent behaviour. In this case it is important to set the parameters that make the run be marked as completed or as a failure. In this case we need to reference The patrol and the distance between the agent and patrol or cauldron to set the end of the run. We also need to set the movement parameters. First I start with the same XZ movement as the tutorial but the agent behaviour wasn't what I expected so I changed into a Z movement + yaw(Y) rotation. This improved the results, another change that helped is that, instead of changing the patrol position or the cauldron position, I changed the agent position in every run, so the fairy spawner and the patrol keeps its normal behaviour, and it also felt more coherent.

```csharp
public void OnEpisodeBegin()
{

}
public Vector3 FindValidSpawnPosition(......)
{

}
```

Here we have the spawn management, where the script reads the spawn radius from the YAML config so I can split the training into 2 phases. The first one, working close to the cauldron, so the Agent can learn to head to the cauldron, and the 2nd where it learns to avoid obstacles. But to avoid false failures, before it places the agent, the script checks if it can be spawned in the place.

```csharp
public override void OnActionRecieved(ActioBuffers _ActionBuffers)
{

}
```
It's important to mention that here I had to change the reward to help the first movements to head to the cauldron with the l_Progress*0.0005f where the ML add a little reward if it doesn't reach the cauldron but it finishes closer than before. I also added a little restriction on walking backwards with a penalty so the first training ended with an agent that made the most of the runs walking backwards instead of rotating and heading to the next point. The result improved a lot so now the Agent is walking backwards only if it's mandatory.

### Configuration (`swordsmanagent_config.YAML`)
```YAML
PEGA AQUI EL CONFIG!!!!!
```
In this first configuration file I tested the tutorial configuration and I tuned for the new agent needs. I made the buffer size bigger and also made bigger the max steps, adding a checkpoint every 100000 steps, so I can take the best agent behaviour. I experimented that training often have a "peak performance" and then make a little drop, so using those checkpoints I can restore the best performing agent. I also looked that trying to make the agent find the cauldron and avoiding the furniture + patrol at once was a bit hard so I divided the training in two parts, the first spawning close to the goal and then forcing the agent to explore the hole map. Then I used generative AI to improve the learning (the prompt is in the Generative AI split). This is the result:

```YAML
ULTIMA VERSION
```

In this last version I could improve the behaviour, reaching a mean reward of (NEW MEAN REWARD)

<div align="center">
	<a href="https://youtu.be/jFBGHBYS4IE"><img src="https://i.ytimg.com/vi/jFBGHBYS4IE/hqdefault.jpg" alt="Collective movement and behaviour tree demo on YouTube"></a>
	<p align="center"><a href="https://youtu.be/jFBGHBYS4IE">Watch demo video on YouTube</a></p>
</div>

## Generative AI
I used generative AI to solve some problems. For example:
<br>
<b> Prompt: </b>
hazme un resumen de los nodos de comportamiento en behaviour de unity 6.3 y explicame que función tiene cada uno comparandose con la teoria generica de behaviour trees

<b> Result: </b>
En **Unity 6.3**, el sistema oficial de árboles de comportamiento se gestiona mediante el paquete **Unity Behavior** (`com.unity.behavior`). Aunque sigue los fundamentos clásicos de la teoría de *Behavior Trees* (BT), Unity renombra varios conceptos tradicionales para hacerlos más legibles en lenguaje natural e introduce un modelo híbrido dirigido por eventos (*event-driven*) y nodos de unión (*Join*) que lo acercan ligeramente a un grafo de flujo.

---

### 1. Tabla Comparativa: Unity Behavior vs. Teoría Genérica de BT

| Categoría Teórica (BT Clásico) | Nombre en Unity Behavior | Función Principal |
| --- | --- | --- |
| **Root (Raíz)** | **On Start** / **Event Nodes** | Punto de entrada del grafo. En Unity puede reiniciarse en bucle o dispararse mediante eventos. |
| **Sequence (Secuencia / AND)** | **Sequence** | Ejecuta hijos en orden; falla si uno falla y triunfa si todos triunfan. |
| **Selector / Fallback (OR)** | **Try In Order** | Ejecuta hijos en orden hasta que **uno** tenga éxito; solo falla si todos fallan. |
| **Parallel (Paralelo)** | **Run In Parallel** | Ejecuta todas las ramas hijas simultáneamente según una política de éxito/fallo configurada. |
| **Random Selector / Sequence** | **Random** | Elige y ejecuta una rama hija al azar. |
| **Decorator (Decorador)** | **Modifier Nodes** | Nodos con un solo hijo que alteran su ejecución o modifican el estado que devuelve. |
| **Observer / Conditional Abort** | **Abort** / **Restart** / **Conditional Guard** | Interrumpen o reinician ramas activas de forma reactiva cuando cambia una condición del Blackboard. |
| **Leaf / Task (Hoja / Tarea)** | **Action Nodes** | Ejecutan la lógica final (moverse, animar, esperar, modificar variables). |
| *Sin equivalente estricto en BT* | **Join Nodes** (*Wait For All / Any*) | Permiten volver a unir múltiples ramas paralelas en un único flujo hijo. |

---

### 2. Desglose Detallado de los Nodos en Unity 6.3

Unity divide sus nodos en cuatro familias arquitectónicas principales: **Sequencing (Composición)**, **Modifiers (Decoradores)**, **Join (Unión)** y **Actions (Tareas)**, además de los **Events (Raíces)**.

#### A. Nodos de Secuenciación (*Sequencing / Composite Nodes*)

Equivalen a los **nodos compuestos** de la teoría clásica: tienen múltiples hijos y deciden en qué orden evaluarlos.

* **Sequence:** Igual que en la teoría estándar, ejecuta sus ramas de izquierda a derecha (o de arriba abajo). Si un hijo devuelve `Failed`, detiene la ejecución y devuelve `Failed`. Solo devuelve `Succeeded` si todos completan con éxito. *Nota de Unity:* Puedes apilar nodos de acción verticalmente en el editor para crear una `Sequence` implícita sin necesidad de dibujar cables.
* **Try In Order:** Es el clásico **Selector** (o *Fallback*). Prueba opciones por orden de prioridad hasta que una devuelve `Succeeded`, momento en el que deja de evaluar las demás y devuelve éxito.
* **Run In Parallel:** Ejecuta todas sus ramas a la vez. Permite configurar políticas (equivalentes a las políticas *Require One* / *Require All* de la teoría) para decidir si el nodo termina cuando acaba la primera rama o cuando terminan todas.
* **Random:** Selecciona una única rama hija de forma aleatoria. En teoría genérica corresponde a un *Random Selector*.
* **Conditional Branch / Switch / Switch Flag:** Bifurcan el flujo según un booleano o un `Enum` (incluyendo máscaras de bits con `Switch Flag`). Aunque en BT puro esto se hace combinando un *Selector* con condiciones en cada rama, Unity ofrece estos nodos directos para evitar árboles excesivamente profundos.

#### B. Nodos Modificadores (*Modifier Nodes*)

Corresponden exactamente a los **Decoradores (Decorators)** de la teoría de BT: envuelven a un **único** nodo hijo para alterar su comportamiento o transformar el estado que retorna.

* **Inverter:** Invierte el resultado del hijo (`Succeeded` $\$rightarrow `Failed` y viceversa), igual que el decorador *Inverter* / *Negate* clásico.
* **Succeeder:** Fuerza a que la rama devuelva `Succeeded` aunque el hijo falle. Muy útil dentro de una `Sequence` para pasos opcionales que no deben abortar toda la cadena.
* **Repeat:** Vuelve a ejecutar su nodo hijo según un modo configurado (un número fijo de veces, infinitamente, o hasta que falle/triunfe). Equivale al decorador *Repeater* / *Until Fail*.
* **Cooldown:** Impone un tiempo mínimo de espera antes de permitir que su rama vuelva a ejecutarse, idéntico al decorador *Cooldown* estándar.
* **Time Out:** Corta la ejecución de su hijo y devuelve fallo si tarda más de los segundos especificados en completarse (decorador *Time Limit*).
* **Abort y Restart (Observadores):** Mientras la teoría clásica requiere reevaluar el árbol desde la raíz cada *tick* para reaccionar a cambios, Unity implementa un modelo reactivo (similar a los *Observer Aborts* de Unreal Engine). Estos nodos vigilan condiciones del Blackboard: **Abort** cancela la rama en curso si se cumple la condición, mientras que **Restart** la detiene y la vuelve a lanzar desde el principio.

#### C. Nodos de Acción (*Action Nodes*)

Equivalen a los **nodos hoja (*Leaf / Task Nodes*)**: no tienen hijos y ejecutan trabajo real en el motor. Pueden devolver `Running`, `Succeeded` o `Failed`.

* **Conditional Guard:** Evalúa una condición del Blackboard y devuelve `Succeeded` o `Failed` al instante. Es el equivalente directo a un nodo hoja de tipo **Condition** en la teoría genérica.
* **Delay (*Wait / Wait Range*):** Mantiene el estado `Running` durante un tiempo fijo o aleatorio y luego devuelve `Succeeded`.
* **Movimiento y Navegación:** Nodos integrados con `NavMeshAgent` (como *Navigate to Target* o *Patrol*) para desplazar agentes por la escena.
* **Animación y GameObjects:** Permiten disparar parámetros en el `Animator` (*Set Animator Trigger/Bool/Float*), activar/desactivar objetos o reproducir audio.
* **Blackboard y Debug:** Nodos para leer/escribir variables compartidas (*Set Variable Value*) o imprimir mensajes en consola (*Log Message*).
* **Subgraphs:** Permiten encapsular otro *Behavior Graph* dentro de un nodo para reutilizar comportamientos modulares (por ejemplo, un subárbol de "Combate" dentro de un árbol general de "Guardia").

#### D. Nodos de Unión (*Join Nodes*) — *Diferencia clave con la teoría*

En un *Behavior Tree* estricto, la estructura es un árbol acíclico donde cada nodo tiene **un solo padre**. Unity rompe esta restricción permitiendo que múltiples ramas paralelas converjan de nuevo mediante dos nodos:

* **Wait For All:** Tiene múltiples entradas y una salida; espera a que **todas** las ramas padre conectadas finalicen antes de ejecutar su nodo hijo.
* **Wait For Any:** Ejecuta su nodo hijo en cuanto **cualquiera** de las ramas padre conectadas termina.

#### E. Nodos de Evento (*Event Nodes*)

En la teoría clásica existe un único nodo raíz (*Root*) que recibe pulsos (*ticks*) constantemente. En Unity 6.3, además del nodo raíz estándar (**On Start**, que puede configurarse para repetirse en bucle), existen **Event Nodes** que actúan como raíces secundarias basadas en mensajes, permitiendo que el agente reaccione a eventos externos del juego sin evaluar continuamente ramas innecesarias.

---

### 3. Diferencias Clave de Estados

Mientras que la teoría genérica define 3 estados básicos (`Running`, `Success`, `Failure`), Unity Behavior amplía los estados internos a **6** para gestionar la asincronía y las interrupciones:

1. **Uninitialized:** El nodo aún no ha sido alcanzado en la ejecución actual.
2. **Running:** El nodo está ejecutando su lógica activa.
3. **Waiting:** Específico de nodos padre/unión que están pausados esperando a que terminen sus hijos o ramas previas.
4. **Succeeded:** Completado con éxito.
5. **Failed:** Falló en su ejecución o condición.
6. **Interrupted:** El nodo estaba en ejecución pero fue detenido externamente por un nodo *Abort* o *Restart*.

Para ver en funcionamiento práctico los nodos principales de control de flujo (*Sequence*, *Try In Order*, *Run In Parallel* y *Random*), consulta el tutorial oficial [Control Flow Nodes in Unity Behavior](https://www.youtube.com/watch?v=UINw_7wHNSc). Este vídeo demuestra paso a paso cómo se comporta cada nodo de secuenciación dentro del editor visual de Unity.