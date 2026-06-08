using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace TankSimulator.Examples
{
    /// <summary>
    /// Example NetLogic code for using the TankSimulator in FactoryTalk Optix
    /// This demonstrates how to integrate the simulator with the HMI
    /// </summary>
    public class TankSimulatorExample
    {
        private TankSimulator _simulator;
        private Stopwatch _simulationTimer;
        private int _updateIntervalMs;
        
        /// <summary>
        /// Initializes the simulator
        /// Call this once when the HMI screen opens
        /// </summary>
        public void InitializeSimulator()
        {
            _simulator = new TankSimulator();
            _simulationTimer = new Stopwatch();
            _updateIntervalMs = (int)(Constants.SIMULATION_TIME_STEP * 1000); // Convert to milliseconds
        }
        
        /// <summary>
        /// Starts the simulation
        /// Call this when the user clicks "Start" button
        /// </summary>
        public void StartSimulation()
        {
            _simulator.Start();
            _simulationTimer.Restart();
        }
        
        /// <summary>
        /// Stops the simulation
        /// </summary>
        public void StopSimulation()
        {
            _simulator.Stop();
            _simulationTimer.Stop();
        }
        
        /// <summary>
        /// Updates simulation - call this periodically (every 100 ms)
        /// Can be called from a periodic task or timer event
        /// </summary>
        public void PeriodicUpdate()
        {
            if (_simulator.IsRunning)
            {
                _simulator.Update();
            }
        }
        
        /// <summary>
        /// Example: Set pump flow manually (Manual Control Mode)
        /// </summary>
        public void SetPumpFlowManual(double flowLitersPerMinute)
        {
            _simulator.SetControlMode(TankSimulator.ControlMode.Manual);
            _simulator.SetPumpFlow(flowLitersPerMinute);
        }
        
        /// <summary>
        /// Example: Enable automatic PID control
        /// </summary>
        public void EnableAutomaticControl(double setpointLiters)
        {
            _simulator.SetControlMode(TankSimulator.ControlMode.Automatic);
            _simulator.SetPIDSetpoint(setpointLiters);
        }
        
        /// <summary>
        /// Example: Adjust PID tuning parameters
        /// </summary>
        public void TunePIDController(double kp, double ki, double kd)
        {
            _simulator.SetPIDGains(kp, ki, kd);
        }
        
        /// <summary>
        /// Example: Manually control outlet valve
        /// </summary>
        public void SetOutletValvePosition(double position)
        {
            // Position: 0.0 = closed, 1.0 = fully open
            _simulator.SetValvePosition(position);
        }
        
        /// <summary>
        /// Example: Reset simulation to initial state
        /// </summary>
        public void ResetSimulation()
        {
            _simulator.Reset();
            _simulationTimer.Stop();
        }
        
        // ===== Data Access Methods for HMI Binding =====
        
        /// <summary>
        /// Gets current tank level in liters
        /// Bind this to a gauge or numeric display
        /// </summary>
        public double GetTankLevel()
        {
            return _simulator.TankLevel;
        }
        
        /// <summary>
        /// Gets tank level as percentage (0-100)
        /// Bind this to a bar chart or progress indicator
        /// </summary>
        public double GetTankLevelPercent()
        {
            return _simulator.TankLevelPercent;
        }
        
        /// <summary>
        /// Gets measured level (with sensor noise)
        /// </summary>
        public double GetMeasuredLevel()
        {
            return _simulator.MeasuredLevel;
        }
        
        /// <summary>
        /// Gets pump flow in liters/minute
        /// </summary>
        public double GetPumpFlow()
        {
            return _simulator.PumpFlow;
        }
        
        /// <summary>
        /// Gets outlet valve flow
        /// </summary>
        public double GetValveFlow()
        {
            return _simulator.ValveFlow;
        }
        
        /// <summary>
        /// Gets outlet valve position (0.0-1.0)
        /// </summary>
        public double GetValvePosition()
        {
            return _simulator.ValvePosition;
        }
        
        /// <summary>
        /// Gets net flow (inlet - outlet)
        /// </summary>
        public double GetNetFlow()
        {
            return _simulator.NetFlow;
        }
        
        /// <summary>
        /// Gets current alarm state
        /// Bind to indicator light or label
        /// </summary>
        public AlarmLevel GetAlarmLevel()
        {
            return _simulator.CurrentAlarm;
        }
        
        /// <summary>
        /// Gets alarm message
        /// Bind to text label
        /// </summary>
        public string GetAlarmMessage()
        {
            return _simulator.AlarmMessage;
        }
        
        /// <summary>
        /// Gets simulation time in seconds
        /// </summary>
        public double GetSimulationTime()
        {
            return _simulator.SimulationTime;
        }
        
        // ===== Diagnostic Methods =====
        
        /// <summary>
        /// Prints status to console/log
        /// </summary>
        public void PrintSimulatorStatus()
        {
            System.Diagnostics.Trace.WriteLine(_simulator.GetSimulatorStatus());
        }
        
        /// <summary>
        /// Gets alarm history as text
        /// </summary>
        public string GetAlarmHistory()
        {
            List<string> history = _simulator.GetAlarmHistory();
            if (history.Count == 0)
                return "No alarms recorded.";
            
            string result = "";
            foreach (var alarm in history)
                result += alarm + "\n";
            
            return result;
        }
        
        /// <summary>
        /// Exports simulation data as CSV
        /// </summary>
        public string ExportSimulationData()
        {
            return _simulator.ExportData();
        }
    }
    
    // ===== Example Usage / Test Code =====
    
    /// <summary>
    /// Demonstration of the tank simulator
    /// Shows how to use the simulator in an actual scenario
    /// </summary>
    public class SimulationDemo
    {
        public static void RunDemo()
        {
            var simulator = new TankSimulator();
            
            // Start in automatic mode with level control
            simulator.Start();
            simulator.SetControlMode(TankSimulator.ControlMode.Automatic);
            simulator.SetPIDSetpoint(Constants.TANK_VOLUME_CAPACITY * 0.65); // Target 65% full
            
            Console.WriteLine("=== TANK SIMULATOR DEMO ===\n");
            Console.WriteLine("Scenario: Automatic level control with PID\n");
            
            // Run simulation for 10 seconds (100 updates at 0.1 second intervals)
            for (int i = 0; i < 100; i++)
            {
                simulator.Update();
                
                // Print status every second
                if (i % 10 == 0)
                {
                    Console.WriteLine($"Time: {simulator.SimulationTime:F1}s | " +
                                    $"Level: {simulator.TankLevel:F0}L ({simulator.TankLevelPercent:F1}%) | " +
                                    $"Pump: {simulator.PumpFlow:F2}L/min | " +
                                    $"Valve: {simulator.ValvePosition:F2} | " +
                                    $"Alarm: {simulator.AlarmMessage}");
                }
            }
            
            Console.WriteLine("\n" + simulator.GetLogStatistics());
        }
    }
}
