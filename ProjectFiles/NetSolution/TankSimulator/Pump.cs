using System;

namespace TankSimulator
{
    /// <summary>
    /// Represents an inlet pump with first-order response dynamics
    /// Models pump acceleration/deceleration and flow limitations
    /// </summary>
    public class Pump
    {
        private double _requestedFlow;      // Requested flow setpoint
        private double _actualFlow;         // Actual pump output flow
        private double _responseTime;       // Time constant for pump response
        private bool _enabled;
        
        public Pump(double responseTime = Constants.PUMP_RESPONSE_TIME)
        {
            _responseTime = responseTime;
            _requestedFlow = 0.0;
            _actualFlow = 0.0;
            _enabled = true;
        }
        
        /// <summary>
        /// Gets the actual pump output flow in liters/minute
        /// </summary>
        public double ActualFlow
        {
            get { return _actualFlow; }
        }
        
        /// <summary>
        /// Gets the requested flow setpoint
        /// </summary>
        public double RequestedFlow
        {
            get { return _requestedFlow; }
        }
        
        /// <summary>
        /// Gets or sets pump enabled state
        /// </summary>
        public bool Enabled
        {
            get { return _enabled; }
            set { _enabled = value; }
        }
        
        /// <summary>
        /// Gets the response lag between requested and actual flow
        /// </summary>
        public double ResponseLag
        {
            get { return Math.Abs(_requestedFlow - _actualFlow); }
        }
        
        /// <summary>
        /// Sets the requested pump flow rate
        /// </summary>
        public void SetFlow(double flowRequest)
        {
            // Clamp to pump limits
            _requestedFlow = Math.Max(Constants.PUMP_MIN_FLOW, 
                                     Math.Min(Constants.PUMP_MAX_FLOW, flowRequest));
            
            // If disabled, set to zero
            if (!_enabled)
                _requestedFlow = 0.0;
        }
        
        /// <summary>
        /// Updates pump output with first-order response dynamics
        /// Uses exponential approach: Flow(t) = Flow_desired + (Flow_initial - Flow_desired) * exp(-t/tau)
        /// </summary>
        public void Update()
        {
            // Clamp time constant to prevent numerical issues
            double tau = Math.Max(_responseTime, 0.01);
            
            // Time step in seconds
            double dt = Constants.SIMULATION_TIME_STEP;
            
            // First-order response (exponential approach)
            double alpha = dt / (tau + dt);
            _actualFlow = _actualFlow + alpha * (_requestedFlow - _actualFlow);
            
            // Additional safety clamp
            if (_actualFlow < 0)
                _actualFlow = 0.0;
            else if (_actualFlow > Constants.PUMP_MAX_FLOW)
                _actualFlow = Constants.PUMP_MAX_FLOW;
        }
        
        /// <summary>
        /// Returns pump status information
        /// </summary>
        public override string ToString()
        {
            return $"Pump: Enabled={_enabled}, Requested={_requestedFlow:F2}L/min, " +
                   $"Actual={_actualFlow:F2}L/min, Lag={ResponseLag:F2}L/min";
        }
        
        /// <summary>
        /// Resets pump to idle state
        /// </summary>
        public void Reset()
        {
            _requestedFlow = 0.0;
            _actualFlow = 0.0;
            _enabled = true;
        }
    }
}
