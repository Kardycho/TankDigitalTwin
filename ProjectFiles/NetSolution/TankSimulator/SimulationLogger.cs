using System;
using System.Collections.Generic;
using System.Text;

namespace TankSimulator
{
    /// <summary>
    /// Logs simulation data with configurable buffer size
    /// Provides historical data for trending and diagnostics
    /// </summary>
    public class SimulationLogger
    {
        private class LogEntry
        {
            public double Timestamp { get; set; }
            public double TankLevel { get; set; }
            public double MeasuredLevel { get; set; }
            public double PumpFlow { get; set; }
            public double ValvePosition { get; set; }
            public double ValveFlow { get; set; }
            public double NetFlow { get; set; }
            public AlarmState AlarmState { get; set; }
        }
        
        private Queue<LogEntry> _logBuffer;
        private int _maxBufferSize;
        private double _lastLogTime;
        private double _logInterval;
        
        public SimulationLogger(int maxBufferSize = 6000, double logInterval = 1.0)
        {
            _maxBufferSize = maxBufferSize;
            _logBuffer = new Queue<LogEntry>(maxBufferSize);
            _lastLogTime = 0.0;
            _logInterval = logInterval; // Log every N seconds
        }
        
        /// <summary>
        /// Logs simulation data if interval has elapsed
        /// </summary>
        public void Log(double timestamp, Tank tank, Pump pump, Valve valve, AlarmState alarmState)
        {
            if (timestamp - _lastLogTime >= _logInterval)
            {
                var entry = new LogEntry
                {
                    Timestamp = timestamp,
                    TankLevel = tank.CurrentLevel,
                    MeasuredLevel = tank.MeasuredLevel,
                    PumpFlow = pump.ActualFlow,
                    ValvePosition = valve.Position,
                    ValveFlow = valve.ActualFlow,
                    NetFlow = tank.NetFlow,
                    AlarmState = alarmState
                };
                
                _logBuffer.Enqueue(entry);
                
                // Remove oldest entry if buffer is full
                if (_logBuffer.Count > _maxBufferSize)
                    _logBuffer.Dequeue();
                
                _lastLogTime = timestamp;
            }
        }
        
        /// <summary>
        /// Gets the number of logged entries
        /// </summary>
        public int EntryCount
        {
            get { return _logBuffer.Count; }
        }
        
        /// <summary>
        /// Exports log as CSV string
        /// </summary>
        public string ExportAsCSV()
        {
            StringBuilder csv = new StringBuilder();
            
            // Header
            csv.AppendLine("Time(s),TankLevel(L),MeasuredLevel(L),PumpFlow(L/min),ValvePos(0-1),ValveFlow(L/min),NetFlow(L/min),AlarmState");
            
            // Data
            foreach (var entry in _logBuffer)
            {
                csv.AppendLine(
                    $"{entry.Timestamp:F2}," +
                    $"{entry.TankLevel:F2}," +
                    $"{entry.MeasuredLevel:F2}," +
                    $"{entry.PumpFlow:F2}," +
                    $"{entry.ValvePosition:F3}," +
                    $"{entry.ValveFlow:F2}," +
                    $"{entry.NetFlow:F2}," +
                    $"{entry.AlarmState}");
            }
            
            return csv.ToString();
        }
        
        /// <summary>
        /// Gets statistics from logged data
        /// </summary>
        public string GetStatistics()
        {
            if (_logBuffer.Count == 0)
                return "No data logged yet.";
            
            double minLevel = double.MaxValue;
            double maxLevel = double.MinValue;
            double avgLevel = 0.0;
            double maxFlow = 0.0;
            
            foreach (var entry in _logBuffer)
            {
                minLevel = Math.Min(minLevel, entry.TankLevel);
                maxLevel = Math.Max(maxLevel, entry.TankLevel);
                avgLevel += entry.TankLevel;
                maxFlow = Math.Max(maxFlow, Math.Abs(entry.NetFlow));
            }
            
            avgLevel /= _logBuffer.Count;
            
            StringBuilder stats = new StringBuilder();
            stats.AppendLine($"Log Statistics ({_logBuffer.Count} entries):");
            stats.AppendLine($"  Min Level: {minLevel:F2}L ({(minLevel / Constants.TANK_VOLUME_CAPACITY * 100):F1}%)");
            stats.AppendLine($"  Max Level: {maxLevel:F2}L ({(maxLevel / Constants.TANK_VOLUME_CAPACITY * 100):F1}%)");
            stats.AppendLine($"  Avg Level: {avgLevel:F2}L ({(avgLevel / Constants.TANK_VOLUME_CAPACITY * 100):F1}%)");
            stats.AppendLine($"  Max Net Flow: {maxFlow:F2}L/min");
            
            return stats.ToString();
        }
        
        /// <summary>
        /// Clears all logged data
        /// </summary>
        public void Clear()
        {
            _logBuffer.Clear();
            _lastLogTime = 0.0;
        }
    }
}
