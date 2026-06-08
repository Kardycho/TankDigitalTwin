using System;

namespace TankSimulator
{
    /// <summary>
    /// Represents a water tank with dynamic water level simulation
    /// Implements first-order tank dynamics with inlet and outlet flows
    /// </summary>
    public class Tank
    {
        // State variables
        private double _currentLevel;      // Current water level in liters
        private double _inletFlow;         // Current inlet flow rate (liters/minute)
        private double _outletFlow;        // Current outlet flow rate (liters/minute)
        private double _netFlow;           // Net flow rate (inlet - outlet)
        
        // Noise simulation
        private Random _random;
        private double _lastNoisyLevel;
        
        public Tank()
        {
            _currentLevel = Constants.TANK_VOLUME_CAPACITY * 0.5; // Start at 50% capacity
            _inletFlow = 0.0;
            _outletFlow = 0.0;
            _netFlow = 0.0;
            _lastNoisyLevel = _currentLevel;
            _random = new Random();
        }
        
        /// <summary>
        /// Gets the current water level in liters
        /// </summary>
        public double CurrentLevel
        {
            get { return _currentLevel; }
        }
        
        /// <summary>
        /// Gets the current water level as a percentage (0-100%)
        /// </summary>
        public double LevelPercentage
        {
            get { return (_currentLevel / Constants.TANK_VOLUME_CAPACITY) * 100.0; }
        }
        
        /// <summary>
        /// Gets the measured level with simulated sensor noise
        /// </summary>
        public double MeasuredLevel
        {
            get { return _lastNoisyLevel; }
        }
        
        /// <summary>
        /// Gets the net flow rate (inlet - outlet) in liters/minute
        /// </summary>
        public double NetFlow
        {
            get { return _netFlow; }
        }
        
        /// <summary>
        /// Gets the inlet flow rate in liters/minute
        /// </summary>
        public double InletFlow
        {
            get { return _inletFlow; }
        }
        
        /// <summary>
        /// Gets the outlet flow rate in liters/minute
        /// </summary>
        public double OutletFlow
        {
            get { return _outletFlow; }
        }
        
        /// <summary>
        /// Sets the inlet flow rate (controlled by pump)
        /// </summary>
        public void SetInletFlow(double flowRate)
        {
            _inletFlow = Math.Max(Constants.PUMP_MIN_FLOW, 
                                 Math.Min(Constants.PUMP_MAX_FLOW, flowRate));
        }
        
        /// <summary>
        /// Sets the outlet flow rate (controlled by valve)
        /// </summary>
        public void SetOutletFlow(double flowRate)
        {
            _outletFlow = Math.Max(0.0, 
                                  Math.Min(Constants.VALVE_MAX_FLOW, flowRate));
        }
        
        /// <summary>
        /// Simulates tank dynamics for one time step
        /// Uses Euler integration method for differential equation:
        /// dLevel/dt = (InletFlow - OutletFlow) in liters/minute
        /// </summary>
        public void Update()
        {
            // Calculate net flow (liters/minute)
            _netFlow = _inletFlow - _outletFlow;
            
            // Update level (convert time step from seconds to minutes)
            double timeStepMinutes = Constants.SIMULATION_TIME_STEP / 60.0;
            double levelChange = _netFlow * timeStepMinutes;
            
            _currentLevel += levelChange;
            
            // Clamp level between 0 and max capacity
            if (_currentLevel < 0)
                _currentLevel = 0;
            else if (_currentLevel > Constants.TANK_VOLUME_CAPACITY)
                _currentLevel = Constants.TANK_VOLUME_CAPACITY;
            
            // Add measurement noise to simulate sensor behavior
            UpdateMeasuredLevel();
        }
        
        /// <summary>
        /// Updates the measured level with Gaussian noise
        /// </summary>
        private void UpdateMeasuredLevel()
        {
            // Add noise as percentage of current level
            double noisePercent = (Constants.MEASUREMENT_NOISE / 100.0) * _currentLevel;
            double noise = (_random.NextDouble() - 0.5) * 2.0 * noisePercent;
            
            _lastNoisyLevel = _currentLevel + noise;
            
            // Clamp noisy measurement
            if (_lastNoisyLevel < 0)
                _lastNoisyLevel = 0;
            else if (_lastNoisyLevel > Constants.TANK_VOLUME_CAPACITY)
                _lastNoisyLevel = Constants.TANK_VOLUME_CAPACITY;
        }
        
        /// <summary>
        /// Returns current tank status information
        /// </summary>
        public override string ToString()
        {
            return $"Tank Level: {_currentLevel:F2}L ({LevelPercentage:F1}%), " +
                   $"Inlet: {_inletFlow:F2}L/min, " +
                   $"Outlet: {_outletFlow:F2}L/min, " +
                   $"Net Flow: {_netFlow:F2}L/min";
        }
        
        /// <summary>
        /// Resets tank to initial state
        /// </summary>
        public void Reset()
        {
            _currentLevel = Constants.TANK_VOLUME_CAPACITY * 0.5;
            _inletFlow = 0.0;
            _outletFlow = 0.0;
            _netFlow = 0.0;
            _lastNoisyLevel = _currentLevel;
        }
    }
}
