# Digital Twin Simulation Engine (DTSE)

A high-performance **Discrete Event Simulation (DES)** engine built in C# to model, analyze, and optimize industrial processes. The engine specializes in modeling complex task dependencies and resource constraints to identify operational bottlenecks in a Digital Twin environment.

---

## 🏗️ Architecture & Core Logic

The engine follows the **DES** paradigm, where the simulation clock "jumps" from one event to the next (Task Start/End) rather than incrementing linearly. This approach ensures maximum computational efficiency even for long-term industrial processes.

### 🧩 Key Technical Terms

| Term | Description |
| :--- | :--- |
| **DAG (Directed Acyclic Graph)** | The mathematical representation of the process flow. Tasks are Nodes, and dependencies are directed Edges. The "Acyclic" nature ensures no infinite loops exist. |
| **Discrete Event Simulation (DES)** | A simulation method where the state of the system changes only at discrete points in time when specific events occur. |
| **Resource Contention** | A scenario where multiple tasks compete for the same limited resources, causing delays. |
| **SJF (Shortest Job First)** | The scheduling heuristic used in the `ReadyPool`. Priority is given to shorter tasks to maximize system throughput. |
| **Bottleneck** | The specific resource that causes the most cumulative delay because its demand exceeds its available capacity. |

---

## 🛠️ System Components

### 1. `SimulationEngine`
The orchestrator of the simulation. It manages the **Main Event Loop**, advances the `SimulationClock`, and coordinates between dependency and resource managers.

### 2. `DependencyManager`
Handles the **DAG logic**. It tracks the status of all tasks and determines when a task is "unlocked" (i.e., all its prerequisites are completed).

### 3. `ResourceManager`
Maintains the inventory of physical assets. It uses **Atomic Acquire/Release** logic to ensure that tasks only start when their specific resource requirements are fully met.

### 4. `TaskHandler`
Manages the lifecycle of a `TaskExecution`. It calculates exact start/end times and records the state of each task during the simulation run.



---

## 📈 Advanced Analysis Features

### Bottleneck Identification Logic
The engine tracks efficiency by monitoring the "Ready-to-Start" gap. A resource is identified as a bottleneck based on the following calculation:

$$WaitTime = ActualStartTime - ReadyAtTime$$

* **`ReadyAtTime`**: The exact timestamp when all logical dependencies were met.
* **`ActualStartTime`**: The timestamp when resources finally became available to start the task.

The engine aggregates these delays across all resources to pinpoint exactly which asset is slowing down the entire operation.



---

## 🚀 Execution Flow

1.  **Initialization**: Identify **Initial Tasks** (tasks with zero dependencies) and move them to the `ReadyPool`.
2.  **Resource Check**: The `TaskHandler` scans the `ReadyPool` (sorted by SJF) and acquires resources for available tasks.
3.  **Event Queuing**: Active tasks are pushed into a **Priority Queue**, ordered by their calculated `EndTime`.
4.  **Time Leap**: The engine dequeues the next event, jumps the `SimulationClock` to that time, and marks the task as `Complete`.
5.  **Chain Reaction**: Completing a task triggers the `DependencyManager` to check for newly unlocked tasks.
6.  **Finalization**: Once the queue is empty, the engine generates a `SimulationResult` containing the total duration and bottleneck analysis.

---

## 📊 Output Metrics
* **Total Project Lead Time**: Total time from start to finish.
* **Execution Log**: A detailed timeline of every task performed.
* **Resource Utilization**: A report identifying the "Critical Resource" causing the most significant delays.

### Future Roadmap
* **Stochastic Modeling**: Implementing Gaussian distribution for task durations to account for real-world uncertainty.
* **Cost Estimation Layer**: Integrating hourly rates for resources to calculate Total Cost of Ownership (TCO).