using System;

namespace TankSimulator
{
    /// <summary>
    /// Represents an outlet valve with analog position control
    /// Includes random disturbances to simulate real-world behavior
    /// </summary>
    public class Valve
    {
        private double _position;           // Valve position (0.0 = closed, 1.0 = fully open)
        private double _actualFlow;         // Actual flow through valve
        private double _responseTime;       // Time constant for valve response
        private Random _random;
        private double _disturbanceOffset;  // Random disturbance component
        private double _lastDisturbanceUpdate;
        
        public Valve(double responseTime = Constants.VALVE_RESPONSE_TIME)
        {
            _responseTime = responseTime;
            _position = 0.3;  // Start at 30% open
            _actualFlow = 0.0;
            _random = new Random();
            _disturbanceOffset = 0.0;
            _lastDisturbanceUpdate = 0.0;
        }
        
        /// <summary>
        /// Gets the valve position (0.0 - 1.0)
        /// </summary>
        public double Position
        {
            get { return _position; }
        }
        
        /// <summary>
        /// Gets the actual flow through valve in liters/minute
        /// </summary>
        public double ActualFlow
        {
            get { return _actualFlow; }
        }
        
        /// <summary>
        /// Sets the valve position (0.0 = closed, 1.0 = fully open)
        /// </summary>
        public void SetPosition(double position)
        {
            // Clamp position
            double newPosition = Math.Max(0.0, Math.Min(1.0, position));
            _position = newPosition;
        }
        
        /// <summary>
        /// Updates valve with response dynamics and applies random disturbance
        /// </summary>
        public void Update()
        {
            // Update disturbance every 2 seconds
            _lastDisturbanceUpdate += Constants.SIMULATION_TIME_STEP;
            if (_lastDisturbanceUpdate > 2.0)
            {
                // Random variation in outlet flow (±5 L/min)
                _disturbanceOffset = (_random.NextDouble() - 0.5) * 2.0 * 
                                     Constants.RANDOM_OUTLET_DISTURBANCE;
                _lastDisturbanceUpdate = 0.0;
            }
            
            // Calculate flow based on valve position (assumes gravity drainage)
            // Flow is proportional to valve position and max capacity
            // Includes disturbance
            double baseFlow = _position * Constants.VALVE_MAX_FLOW;
            _actualFlow = baseFlow + _disturbanceOffset;
            
            // Clamp flow
            if (_actualFlow < 0)
                _actualFlow = 0.0;
            else if (_actualFlow > Constants.VALVE_MAX_FLOW)
                _actualFlow = Constants.VALVE_MAX_FLOW;
        }
        
        /// <summary>
        /// Simulates a step change in valve position
        /// </summary>
        public void OpenValve(double increment)
        {
            _position += increment;
            if (_position > 1.0)
                _position = 1.0;
        }
        
        /// <summary>
        /// Simulates closing the valve
        /// </summary>
        public void CloseValve(double decrement)
        {
            _position -= decrement;
            if (_position < 0.0)
                _position = 0.0;
        }
        
        /// <summary>
        /// Returns valve status information
        /// </summary>
        public override string ToString()
        {
            return $"Valve: Position={_position:F2} (0-1), " +
                   $"Flow={_actualFlow:F2}L/min, " +
                   $"Disturbance={_disturbanceOffset:F2}L/min";
        }
        
        /// <summary>
        /// Resets valve to initial state
        /// </summary>
        public void Reset()
        {
            _position = 0.3;
            _actualFlow = 0.0;
            _disturbanceOffset = 0.0;
            _lastDisturbanceUpdate = 0.0;
        }
    }
}
