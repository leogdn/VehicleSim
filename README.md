**Author : Léonard Gaudin**

# Project's structure

```text
VehicleSim/
│
├── Assets/
│   │
│   ├── Scenes/
│   │   └── MainScene.unity
│   │
│   ├── Scripts/
│   │   │
│   │   ├── Core/
│   │   │   ├── VehicleState.cs
│   │   │   ├── VehicleConfig.cs
│   │   │   ├── Waypoint.cs
│   │   │   ├── Route.cs
│   │   │   └── VehicleSimulator.cs
│   │   │
│   │   ├── Simulation/
│   │   │   └── SimulationManager.cs
│   │   │
│   │   ├── Presentation/
│   │   │   ├── VehicleView.cs
│   │   │   └── EnvironmentView.cs
│   │   │
│   │   └── UI/
│   │       └── SimulationUI.cs
│   │
│   ├── Tests/
│   │   └── VehicleSimulatorTests.cs
│   │
│   ├── Models/
│   ├── Materials/
│   └── Prefabs/
│
└── README.md
```

## **Role of the Main Files**

| File                       | Responsibility                                                    |
| -------------------------- | ----------------------------------------------------------------- |
| `VehicleState.cs`          | Stores the vehicle's current position, velocity, and orientation. |
| `VehicleConfig.cs`         | Stores the vehicle's configuration parameters.                    |
| `Waypoint.cs`              | Represents a waypoint.                                            |
| `Route.cs`                 | Contains the ordered list of waypoints.                           |
| `VehicleSimulator.cs`      | Calculates the vehicle's evolution over time.                     |
| `SimulationManager.cs`     | Manages the overall simulation process.                           |
| `VehicleView.cs`           | Updates the 3D object based on the calculated state.              |
| `SimulationUI.cs`          | Handles buttons and displayed information.                        |
| `VehicleSimulatorTests.cs` | Tests the behavior of the simulation engine.                      |