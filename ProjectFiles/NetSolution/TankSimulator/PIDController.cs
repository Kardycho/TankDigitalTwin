using System;

namespace TankSimulator
{
    /// <summary>
    /// PID (Proportional-Integral-Derivative) controller for tank level regulation
    /// Controls pump inlet flow to maintain desired tank level
    /// </summary>
    public class PIDController
    {
        private double _kp;                // Proportional gain
        private double _ki;                // Integral gain
        private double _kd;                // Derivative gain
        private double _integral;          // Accumulated integral error
        private double _lastError;         // Previous error for derivative calculation
        private double _lastTime;          // Last update time (for timestamp)
        private double _integralMax;       // Anti-windup limit
        private bool _initialized;
        
        public double SetPoint { get; set; }  // Desired tank level
        public double Output { get; private set; }   // Controller output (pump flow command)
        
        public PIDController(double kp = Constants.PID_KP, 
                           double ki = Constants.PID_KI, 
                           double kd = Constants.PID_KD)
        {
            _kp = kp;
            _ki = ki;
            _kd = kd;
            _integralMax = Constants.PID_INTEGRAL_MAX;
            
            _integral = 0.0;
            _lastError = 0.0;
            _lastTime = 0.0;
            SetPoint = Constants.TANK_VOLUME_CAPACITY * 0.6; // Default setpoint at 60%
            Output = 0.0;
            _initialized = false;
        }
        
        /// <summary>
        /// Sets PID gains
        /// </summary>
        public void SetGains(double kp, double ki, double kd)
        {
            _kp = kp;
            _ki = ki;
            _kd = kd;
        }
        
        /// <summary>
        /// Updates PID controller and returns pump command
        /// </summary>
        /// <param name="processVariable">Current measured tank level</param>
        /// <param name="time">Current time in seconds</param>
        /// <returns>Pump flow command in liters/minute</returns>
        public double Update(double processVariable, double time)
        {
            // Initialize on first call
            if (!_initialized)
            {
                _lastTime = time;
                _lastError = SetPoint - processVariable;
                _initialized = true;
                return 0.0;
            }
            
            // Calculate time delta
            double timeStep = time - _lastTime;
            if (timeStep < 0.001)  // Prevent divide by zero
                timeStep = 0.001;
            
            _lastTime = time;
            
            // Calculate error
            double error = SetPoint - processVariable;
            
            // Proportional term
            double pTerm = _kp * error;
            
            // Integral term with anti-windup
            _integral += error * timeStep;
            if (_integral > _integralMax)
                _integral = _integralMax;
            else if (_integral < -_integralMax)
                _integral = -_integralMax;
            
            double iTerm = _ki * _integral;
            
            // Derivative term
            double dTerm = 0.0;
            if (timeStep > 0.001)
            {
                double errorRate = (error - _lastError) / timeStep;
                dTerm = _kd * errorRate;
            }
            
            _lastError = error;
            
            // Calculate output
            Output = pTerm + iTerm + dTerm;
            
            // Clamp output to pump limits
            if (Output < Constants.PUMP_MIN_FLOW)
                Output = Constants.PUMP_MIN_FLOW;
            else if (Output > Constants.PUMP_MAX_FLOW)
                Output = Constants.PUMP_MAX_FLOW;
            
            return Output;
        }
        
        /// <summary>
        /// Resets controller state
        /// </summary>
        public void Reset()
        {
            _integral = 0.0;
            _lastError = 0.0;
            _lastTime = 0.0;
            Output = 0.0;
            _initialized = false;
        }
        
        /// <summary>
        /// Returns controller status information
        /// </summary>
        public override string ToString()
        {
            return $"PID: SP={SetPoint:F2}L, Output={Output:F2}L/min, " +
                   $"Integral={_integral:F2}, LastError={_lastError:F2}";
        }
    }
}
