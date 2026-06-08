using System;

namespace TankSimulator
{
    /// <summary>
    /// Configuration constants for the tank simulator
    /// </summary>
    public static class Constants
    {
        // Tank specifications
        public const double MAX_TANK_HEIGHT = 2000.0;  // mm
        public const double TANK_DIAMETER = 800.0;      // mm
        public const double TANK_AREA = Math.PI * (TANK_DIAMETER / 2) * (TANK_DIAMETER / 2); // mm²
        public const double TANK_VOLUME_CAPACITY = 10000.0; // liters
        
        // Pump specifications
        public const double PUMP_MAX_FLOW = 800.0;      // liters/minute
        public const double PUMP_MIN_FLOW = 0.0;        // liters/minute
        public const double PUMP_RESPONSE_TIME = 1.0;   // seconds (time constant)
        
        // Outlet valve specifications
        public const double VALVE_MAX_FLOW = 600.0;     // liters/minute
        public const double VALVE_RESPONSE_TIME = 0.5;  // seconds
        
        // Level thresholds (in liters)
        public const double ALARM_HIGH_LEVEL = 9000.0;
        public const double ALARM_LOW_LEVEL = 500.0;
        public const double WARNING_LEVEL = 1000.0;
        
        // PID Controller parameters
        public const double PID_KP = 2.5;               // Proportional gain
        public const double PID_KI = 0.8;               // Integral gain
        public const double PID_KD = 0.1;               // Derivative gain
        public const double PID_INTEGRAL_MAX = 100.0;   // Anti-windup limit
        
        // Simulation parameters
        public const double SIMULATION_TIME_STEP = 0.1; // seconds (100 ms)
        public const double MEASUREMENT_NOISE = 0.5;    // percent of reading
        
        // Disturbance parameters
        public const double RANDOM_OUTLET_DISTURBANCE = 5.0; // liters/minute max random variation
        
        // Minimum time between updates (milliseconds)
        public const int MIN_UPDATE_INTERVAL = 100;
    }
}
