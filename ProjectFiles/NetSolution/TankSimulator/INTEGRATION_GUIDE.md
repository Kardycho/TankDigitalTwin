## FactoryTalk Optix Integration Guide

This guide explains how to integrate the Tank Simulator with your FactoryTalk Optix HMI project.

### Step 1: Add NetLogic Code to Your Project

1. In FactoryTalk Optix Studio, open your project
2. Navigate to the **NetSolution** folder
3. Create a new folder called **TankSimulator** (or import the provided files)
4. Add all `.cs` files to this folder:
   - Constants.cs
   - Tank.cs
   - Pump.cs
   - Valve.cs
   - PIDController.cs
   - AlarmState.cs
   - SimulationLogger.cs
   - TankSimulator.cs
   - TankSimulatorExample.cs

### Step 2: Create NetLogic Handler

Create a new NetLogic class (e.g., `TankSimulatorHandler.cs`):

```csharp
using System;
using UAManagedCore;
using OpcUa = UAManagedCore.OpcUaServices;

namespace YourNamespace.NetSolution
{
    public class TankSimulatorHandler : BaseNetLogic
    {
        // Simulator instance
        private TankSimulator.TankSimulator _simulator;
        
        // UI Variable Binding (create corresponding variables in the UI model)
        [ExportMethod]
        public void InitializeSimulator()
        {
            _simulator = new TankSimulator.TankSimulator();
            Log.Info("Tank Simulator initialized");
        }
        
        [ExportMethod]
        public void StartSimulation()
        {
            if (_simulator != null)
            {
                _simulator.Start();
                Log.Info("Simulation started");
            }
        }
        
        [ExportMethod]
        public void StopSimulation()
        {
            if (_simulator != null)
            {
                _simulator.Stop();
                Log.Info("Simulation stopped");
            }
        }
        
        [ExportMethod]
        public void ResetSimulation()
        {
            if (_simulator != null)
            {
                _simulator.Reset();
                Log.Info("Simulation reset");
            }
        }
        
        [ExportMethod]
        public void SetPumpFlow(double flowLMin)
        {
            if (_simulator != null)
            {
                _simulator.SetControlMode(TankSimulator.TankSimulator.ControlMode.Manual);
                _simulator.SetPumpFlow(flowLMin);
            }
        }
        
        [ExportMethod]
        public void SetValvePosition(double position)
        {
            if (_simulator != null)
            {
                _simulator.SetValvePosition(position);
            }
        }
        
        [ExportMethod]
        public void EnableAutomaticControl(double setpointLiters)
        {
            if (_simulator != null)
            {
                _simulator.SetControlMode(TankSimulator.TankSimulator.ControlMode.Automatic);
                _simulator.SetPIDSetpoint(setpointLiters);
            }
        }
        
        [ExportMethod]
        public void SetPIDGains(double kp, double ki, double kd)
        {
            if (_simulator != null)
            {
                _simulator.SetPIDGains(kp, ki, kd);
            }
        }
        
        // Data getter methods for UI binding
        [ExportMethod]
        public double GetTankLevel()
        {
            return _simulator != null ? _simulator.TankLevel : 0.0;
        }
        
        [ExportMethod]
        public double GetTankLevelPercent()
        {
            return _simulator != null ? _simulator.TankLevelPercent : 0.0;
        }
        
        [ExportMethod]
        public double GetMeasuredLevel()
        {
            return _simulator != null ? _simulator.MeasuredLevel : 0.0;
        }
        
        [ExportMethod]
        public double GetPumpFlow()
        {
            return _simulator != null ? _simulator.PumpFlow : 0.0;
        }
        
        [ExportMethod]
        public double GetValveFlow()
        {
            return _simulator != null ? _simulator.ValveFlow : 0.0;
        }
        
        [ExportMethod]
        public double GetValvePosition()
        {
            return _simulator != null ? _simulator.ValvePosition : 0.0;
        }
        
        [ExportMethod]
        public double GetNetFlow()
        {
            return _simulator != null ? _simulator.NetFlow : 0.0;
        }
        
        [ExportMethod]
        public int GetAlarmLevel()
        {
            return _simulator != null ? (int)_simulator.CurrentAlarm : 0;
        }
        
        [ExportMethod]
        public string GetAlarmMessage()
        {
            return _simulator != null ? _simulator.AlarmMessage : "Not initialized";
        }
        
        [ExportMethod]
        public double GetSimulationTime()
        {
            return _simulator != null ? _simulator.SimulationTime : 0.0;
        }
        
        [ExportMethod]
        public string ExportData()
        {
            return _simulator != null ? _simulator.ExportData() : "No data";
        }
        
        [ExportMethod]
        public string GetStatus()
        {
            return _simulator != null ? _simulator.GetSimulatorStatus() : "Not initialized";
        }
        
        // Called periodically (e.g., from a timer or periodic event)
        public override void ProcessInputs()
        {
            if (_simulator != null)
            {
                _simulator.Update();
            }
        }
        
        public override void Dispose()
        {
            // Cleanup if needed
            base.Dispose();
        }
    }
}
```

### Step 3: Create a Periodic Task

In FactoryTalk Optix Studio:

1. Go to **Edit** → **Project Settings** → **General** → **Periodic Tasks**
2. Create a new periodic task:
   - **Task Name**: `SimulatorUpdateTask`
   - **Period**: `100 ms` (100 milliseconds)
   - **NetLogic**: Reference your TankSimulatorHandler

This ensures the simulator updates at the correct rate (10 Hz).

### Step 4: Create HMI Screen

Create an HMI screen with the following controls:

**Monitoring Section**:
- **Tank Level Display**: Numeric display showing `GetTankLevel()` (0-1000000 L)
- **Level Percentage**: Gauge showing `GetTankLevelPercent()` (0-100%)
- **Tank Visualization**: Rectangle with fill color based on level percentage
- **Pump Flow Display**: Numeric showing `GetPumpFlow()` (L/min)
- **Valve Position Display**: Numeric showing `GetValvePosition()` (0-1)
- **Alarm Indicator**: Color indicator based on `GetAlarmLevel()`
- **Alarm Message**: Text label showing `GetAlarmMessage()`

**Control Section**:
- **Start Button**: Calls `StartSimulation()`
- **Stop Button**: Calls `StopSimulation()`
- **Reset Button**: Calls `ResetSimulation()`
- **Pump Flow Slider**: Value 0-500, calls `SetPumpFlow(value)`
- **Valve Position Slider**: Value 0-1, calls `SetValvePosition(value)`
- **Mode Toggle**: Manual/Automatic
- **Setpoint Input**: Numeric input 0-1000000, calls `EnableAutomaticControl(value)` when in Automatic mode

**Data Section**:
- **Simulation Time Display**: Shows `GetSimulationTime()`
- **Export Button**: Calls `ExportData()` and saves to file
- **Status Text Area**: Shows `GetStatus()`

### Step 5: Example Screen Layout

```
┌─────────────────────────────────────────────┐
│   TANK SIMULATOR - MANUAL CONTROL           │
├─────────────────────────────────────────────┤
│                                             │
│  Tank Level: 750000 L (75%)                 │
│  ██████████████░░░░░░░░░░░░░░               │
│                                             │
│  Pump Flow: 250 L/min                       │
│  Valve Pos: 0.45                            │
│  Net Flow: +150 L/min                       │
│                                             │
│  Alarm: Normal [GREEN]                      │
│                                             │
├─────────────────────────────────────────────┤
│ Controls:                                    │
│ [Start] [Stop] [Reset]                      │
│                                             │
│ Pump: ─●───────── (0-500 L/min)             │
│        250 L/min                            │
│                                             │
│ Valve: ────●────── (0-1)                    │
│        0.45                                 │
│                                             │
│ Mode: ◉ Manual  ○ Automatic                 │
│ Setpoint: [____] L/min                      │
│                                             │
│ Time: 125.3 s  Updates: 1253                │
│ [Export Data]                               │
└─────────────────────────────────────────────┘
```

### Step 6: Variable Binding

In your HMI model, create variables for all simulator outputs:

```
Variables:
├── TankLevel (Double) - Input from GetTankLevel()
├── TankLevelPercent (Double) - Input from GetTankLevelPercent()
├── MeasuredLevel (Double)
├── PumpFlow (Double)
├── ValveFlow (Double)
├── ValvePosition (Double)
├── NetFlow (Double)
├── AlarmLevel (Integer)
├── AlarmMessage (String)
├── SimulationTime (Double)
├── IsRunning (Boolean)
├── ControlMode (Integer) - 0=Manual, 1=Automatic
└── Status (String)
```

### Step 7: Configure Data Binding

In each control:

1. **Numeric Display** (Tank Level):
   - DataBinding → Source: `TankLevel`
   - Format: Fixed decimal with 0 places

2. **Gauge** (Level Percentage):
   - DataBinding → Source: `TankLevelPercent`
   - Min: 0, Max: 100

3. **Slider** (Pump Flow):
   - DataBinding → Source: `PumpFlow`
   - Min: 0, Max: 500
   - OnValueChanged → Call `SetPumpFlow(newValue)`

4. **Slider** (Valve Position):
   - DataBinding → Source: `ValvePosition`
   - Min: 0, Max: 1, Step: 0.01
   - OnValueChanged → Call `SetValvePosition(newValue)`

5. **Text Label** (Alarm):
   - DataBinding → Source: `AlarmMessage`

6. **Color Indicator** (Alarm Light):
   - BackColor property binding:
     - If `AlarmLevel` = 0 → Green
     - If `AlarmLevel` = 1 → Yellow
     - If `AlarmLevel` = 2 or 3 → Red

### Step 8: Trends and Logging

To add real-time trending:

1. Create a new **Trend** widget
2. Bind the following series:
   - Series 1: `TankLevel` (blue line)
   - Series 2: `MeasuredLevel` (dashed blue, with noise)
   - Series 3: `PumpFlow` (green line)
   - Series 4: `ValveFlow` (red line)

### Step 9: Testing

1. Build the project: **Project** → **Build**
2. Run the project: **Project** → **Run**
3. Click **Start** button to begin simulation
4. Adjust sliders and observe tank level changes
5. Switch to Automatic mode and set setpoint
6. Watch PID controller regulate the level

### Tips and Best Practices

1. **Update Rate**: Keep periodic task at 100 ms for stable simulation
2. **UI Responsiveness**: Don't call simulator methods directly from UI events; use ExportMethod
3. **Data Export**: Use timestamp in filename when exporting: `tank_data_{DateTime.Now:yyyyMMdd_HHmmss}.csv`
4. **Trending**: Limit visible trend history to last 5-10 minutes for performance
5. **Safety**: Add user confirmations for critical operations
6. **Logging**: Archive exported CSV files for analysis

### Troubleshooting

**Simulator Not Updating**:
- Check that periodic task is running
- Verify period is set to 100 ms
- Check NetLogic status in output panel

**Tank Level Not Changing**:
- Verify pump is enabled (Pump Flow > 0)
- Check valve is open (Valve Position > 0)
- Ensure simulation is running (IsRunning = true)

**UI Not Updating**:
- Check data bindings are correct
- Verify variables exist in model
- Ensure ExportMethod calls are returning values

**PID Not Working**:
- Verify control mode is Automatic
- Check setpoint is within valid range
- Monitor PID gains in status output

---

For more details, see the main README.md file in the TankSimulator folder.
