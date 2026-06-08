using System;
using System.Collections.Generic;

namespace TankSimulator
{
    /// <summary>
    /// Alarm states for tank level monitoring
    /// </summary>
    public enum AlarmLevel
    {
        Normal = 0,
        Warning = 1,
        HighLevel = 2,
        LowLevel = 3
    }
    
    /// <summary>
    /// Manages alarms and warnings for tank simulation
    /// Implements hysteresis to prevent alarm chatter
    /// </summary>
    public class AlarmState
    {
        private AlarmLevel _currentAlarm;
        private double _lastAlarmChangeTime;
        private double _hysteresisTime;  // Debounce time in seconds
        private List<string> _alarmHistory;
        
        public AlarmState(double hysteresisTime = 2.0)
        {
            _currentAlarm = AlarmLevel.Normal;
            _lastAlarmChangeTime = 0.0;
            _hysteresisTime = hysteresisTime;
            _alarmHistory = new List<string>();
        }
        
        /// <summary>
        /// Gets the current alarm state
        /// </summary>
        public AlarmLevel CurrentAlarm
        {
            get { return _currentAlarm; }
        }
        
        /// <summary>
        /// Gets alarm description
        /// </summary>
        public string AlarmDescription
        {
            get
            {
                switch (_currentAlarm)
                {
                    case AlarmLevel.Normal:
                        return "Normal";
                    case AlarmLevel.Warning:
                        return "Warning: Low water level";
                    case AlarmLevel.HighLevel:
                        return "Alarm: Tank level too high";
                    case AlarmLevel.LowLevel:
                        return "Alarm: Tank level too low";
                    default:
                        return "Unknown";
                }
            }
        }
        
        /// <summary>
        /// Updates alarm state based on tank level
        /// Uses hysteresis to prevent chatter
        /// </summary>
        public void Update(double tankLevel, double currentTime)
        {
            AlarmLevel newAlarm = _currentAlarm;
            
            // Determine new alarm state with hysteresis
            if (tankLevel >= Constants.ALARM_HIGH_LEVEL)
            {
                newAlarm = AlarmLevel.HighLevel;
            }
            else if (tankLevel <= Constants.ALARM_LOW_LEVEL)
            {
                newAlarm = AlarmLevel.LowLevel;
            }
            else if (tankLevel <= Constants.WARNING_LEVEL)
            {
                newAlarm = AlarmLevel.Warning;
            }
            else
            {
                newAlarm = AlarmLevel.Normal;
            }
            
            // Apply hysteresis to prevent rapid changes
            if (newAlarm != _currentAlarm)
            {
                if (currentTime - _lastAlarmChangeTime >= _hysteresisTime)
                {
                    _currentAlarm = newAlarm;
                    _lastAlarmChangeTime = currentTime;
                    
                    // Log alarm change
                    string alarmEntry = $"[{currentTime:F2}s] Alarm: {AlarmDescription} (Level: {tankLevel:F2}L)";
                    _alarmHistory.Add(alarmEntry);
                }
            }
        }
        
        /// <summary>
        /// Gets alarm history
        /// </summary>
        public List<string> GetAlarmHistory()
        {
            return new List<string>(_alarmHistory);
        }
        
        /// <summary>
        /// Clears alarm history
        /// </summary>
        public void ClearHistory()
        {
            _alarmHistory.Clear();
        }
        
        /// <summary>
        /// Returns current alarm status
        /// </summary>
        public override string ToString()
        {
            return $"Alarm: {AlarmDescription}";
        }
        
        /// <summary>
        /// Resets alarm state
        /// </summary>
        public void Reset()
        {
            _currentAlarm = AlarmLevel.Normal;
            _lastAlarmChangeTime = 0.0;
            _alarmHistory.Clear();
        }
    }
}
