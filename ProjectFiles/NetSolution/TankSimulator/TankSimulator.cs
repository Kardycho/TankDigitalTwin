using System;
using System.Collections.Generic;

namespace TankSimulator
{
    /// <summary>
    /// Main tank simulator controller for FactoryTalk Optix NetLogic
    /// Orchestrates all simulation components: tank, pump, valve, PID controller, alarms, and logging
    /// </summary>
    public class TankSimulator
    {
        // Simulation components
        private Tank _tank;
        private Pump _pump;
        private Valve _outlet;
        private PIDController _pidController;
        private AlarmState _alarmState;
        private SimulationLogger _logger;
        
        // Simulation state
        private double _simulationTime;
        private bool _isRunning;
        private bool _pidEnabled;
        private int _updateCount;
        
        // Configuration
        private ControlMode _controlMode;
        private Queue<double> levelDelayBuffer = new Queue<double>();
        private const int DelaySamples = 50; // 50 x 100ms = 5 sekund

        
        public enum ControlMode
        {
            Manual = 0,      // Manual pump and valve control
            Automatic = 1    // PID controller for level regulation
        }
        
        // Public properties for HMI interface
        public double TankLevel { get { return _tank.CurrentLevel; } }
        public double TankLevelPercent { get { return _tank.LevelPercentage; } }
        public double MeasuredLevel { get { return _tank.MeasuredLevel; } }
        public double PumpFlow { get { return _pump.ActualFlow; } }
        public double ValveFlow { get { return _outlet.ActualFlow; } }
        public double ValvePosition { get { return _outlet.Position; } }
        public double NetFlow { get { return _tank.NetFlow; } }
        public double SimulationTime { get { return _simulationTime; } }
        public bool IsRunning { get { return _isRunning; } }
        public AlarmLevel CurrentAlarm { get { return _alarmState.CurrentAlarm; } }
        public string AlarmMessage { get { return _alarmState.AlarmDescription; } }
        public ControlMode CurrentControlMode { get { return _controlMode; } }
        public double PIDSetpoint { get { return _pidController.SetPoint; } }
        public int UpdateCount { get { return _updateCount; } }
        
        /// <summary>
        /// Initializes the tank simulator
        /// </summary>
        public TankSimulator()
        {
            _tank = new Tank();
            _pump = new Pump();
            _outlet = new Valve();
            _pidController = new PIDController();
            _alarmState = new AlarmState();
            _logger = new SimulationLogger();
            
            _simulationTime = 0.0;
            _isRunning = false;
            _pidEnabled = false;
            _updateCount = 0;
            _controlMode = ControlMode.Manual;
            
            // Set default PID setpoint to 60% tank capacity
            _pidController.SetPoint = Constants.TANK_VOLUME_CAPACITY * 0.6;
            for(int i=0;i<DelaySamples;i++)
                {
                    levelDelayBuffer.Enqueue(_tank.CurrentLevel);
                }
        }
        
        /// <summary>
        /// Starts the simulation
        /// </summary>
        public void Start()
        {
            _isRunning = true;
            _simulationTime = 0.0;
            _updateCount = 0;
            _logger.Clear();
        }
        
        /// <summary>
        /// Stops the simulation
        /// </summary>
        public void Stop()
        {
            _isRunning = false;
        }
        
        /// <summary>
        /// Pauses the simulation (can be resumed)
        /// </summary>
        public void Pause()
        {
            _isRunning = false;
        }
        
        /// <summary>
        /// Resumes a paused simulation
        /// </summary>
        public void Resume()
        {
            _isRunning = true;
        }
        
        /// <summary>
        /// Resets simulation to initial state
        /// </summary>
        public void Reset()
        {
            _tank.Reset();
            _pump.Reset();
            _outlet.Reset();
            _pidController.Reset();
            _alarmState.Reset();
            _logger.Clear();
            
            _simulationTime = 0.0;
            _updateCount = 0;
            _pidEnabled = false;
            _controlMode = ControlMode.Manual;
            _pidController.SetPoint = Constants.TANK_VOLUME_CAPACITY * 0.6;
        }
        
        /// <summary>
        /// Sets the control mode (Manual or Automatic PID)
        /// </summary>
        public void SetControlMode(ControlMode mode)
        {
            _controlMode = mode;
            if (mode == ControlMode.Automatic)
                _pidEnabled = true;
            else
                _pidEnabled = false;
        }
        
        /// <summary>
        /// Manual pump control - sets pump flow directly (liters/minute)
        /// </summary>
        public void SetPumpFlow(double flowRequest)
        {
            if (_controlMode == ControlMode.Manual)
            {
                _pump.SetFlow(flowRequest);
            }
        }
        
        /// <summary>
        /// Manual valve control - sets outlet valve position (0.0 to 1.0)
        /// </summary>
        public void SetValvePosition(double position)
        {
            _outlet.SetPosition(position);
        }
        
        /// <summary>
        /// Sets the PID controller setpoint for tank level in liters
        /// </summary>
        public void SetPIDSetpoint(double levelSetpoint)
        {
            _pidController.SetPoint = Math.Max(0.0, Math.Min(Constants.TANK_VOLUME_CAPACITY, levelSetpoint));
        }
        
        /// <summary>
        /// Sets PID controller gains
        /// </summary>
        public void SetPIDGains(double kp, double ki, double kd)
        {
            _pidController.SetGains(kp, ki, kd);
        }
        
        /// <summary>
        /// Performs one simulation step
        /// Call this regularly to advance simulation (e.g., 100 ms intervals)
        /// </summary>
        public void Update()
        {
            if (!_isRunning)
                return;
            
            // Update PID controller if in automatic mode
            if (_pidEnabled && _controlMode == ControlMode.Automatic)
            {
                levelDelayBuffer.Enqueue(_tank.MeasuredLevel);
                double delayedLevel = levelDelayBuffer.Dequeue();
                double pumpCommand = _pidController.Update(delayedLevel, _simulationTime);
                _pump.SetFlow(pumpCommand);
            }
            
            // Update pump and valve
            _pump.Update();
            _outlet.Update();
            
            // Apply flows to tank
            _tank.SetInletFlow(_pump.ActualFlow);
            _tank.SetOutletFlow(_outlet.ActualFlow);
            
            // Update tank level
            _tank.Update();
            
            // Update alarms
            _alarmState.Update(_tank.CurrentLevel, _simulationTime);
            
            // Log data
            _logger.Log(_simulationTime, _tank, _pump, _outlet, _alarmState);
            
            // Advance time
            _simulationTime += Constants.SIMULATION_TIME_STEP;
            _updateCount++;
        }
        
        /// <summary>
        /// Gets pump status information
        /// </summary>
        public string GetPumpStatus()
        {
            return _pump.ToString();
        }
        
        /// <summary>
        /// Gets valve status information
        /// </summary>
        public string GetValveStatus()
        {
            return _outlet.ToString();
        }
        
        /// <summary>
        /// Gets tank status information
        /// </summary>
        public string GetTankStatus()
        {
            return _tank.ToString();
        }
        
        /// <summary>
        /// Gets PID controller status
        /// </summary>
        public string GetPIDStatus()
        {
            return _pidController.ToString();
        }
        
        /// <summary>
        /// Gets comprehensive simulator status
        /// </summary>
        public string GetSimulatorStatus()
        {
            string status = $"\n{_tank}\n" +
                            $"{_pump}\n" +
                            $"{_outlet}\n" +
                            $"{_alarmState}\n";

    if (_pidEnabled)
{
    status += $"{_pidController}\n";
}
            
            return status;
        }
        
        /// <summary>
        /// Exports logged data as CSV
        /// </summary>
        public string ExportData()
        {
            return _logger.ExportAsCSV();
        }
        
        /// <summary>
        /// Gets log statistics
        /// </summary>
        public string GetLogStatistics()
        {
            return _logger.GetStatistics();
        }
        
        /// <summary>
        /// Gets alarm history
        /// </summary>
        public List<string> GetAlarmHistory()
        {
            return _alarmState.GetAlarmHistory();
        }
    }
}

