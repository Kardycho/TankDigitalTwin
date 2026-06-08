#region Using directives
using System;
using UAManagedCore;
using OpcUa = UAManagedCore.OpcUa;
using FTOptix.UI;
using FTOptix.HMIProject;
using FTOptix.NativeUI;
using FTOptix.Retentivity;
using FTOptix.CoreBase;
using FTOptix.Core;
using FTOptix.NetLogic;
#endregion

public class TankSimulatorHandler : BaseNetLogic
{
    private TankSimulator.TankSimulator sim;
    private PeriodicTask simulationTask;

public double PIDKp { get; set; } = 2.0;
public double PIDKi { get; set; } = 0.1;
public double PIDKd { get; set; } = 0.01;

public override void Start()
{
    sim = new TankSimulator.TankSimulator();

    PIDKp = 2.0;
    PIDKi = 0.1;
    PIDKd = 0.01;

    Project.Current.GetVariable("Model/Simulator/PIDKp").Value = PIDKp;
    Project.Current.GetVariable("Model/Simulator/PIDKi").Value = PIDKi;
    Project.Current.GetVariable("Model/Simulator/PIDKd").Value = PIDKd;
    Project.Current.GetVariable("Model/Zmienne_pomocnicze/SetAutomaticLevel").Value = 6000.0;
    Project.Current.GetVariable("Model/Zmienne_pomocnicze/SetValvePosition").Value = 0.30;

    sim.SetPIDGains(PIDKp, PIDKi, PIDKd);
    sim.SetPIDSetpoint(6000.0);
    sim.SetValvePosition(0.30);

    simulationTask = new PeriodicTask(UpdateSimulation, 100, LogicObject);
    simulationTask.Start();
}

    public override void Stop()
    {
        simulationTask?.Dispose();
        sim?.Stop();
    }

    private void UpdateSimulation()
    {


    // Odczyt nastaw PID z Optix
    double kp = (double)Project.Current.GetVariable("Model/Simulator/PIDKp").Value;
    double ki = (double)Project.Current.GetVariable("Model/Simulator/PIDKi").Value;
    double kd = (double)Project.Current.GetVariable("Model/Simulator/PIDKd").Value;

    PIDKp = kp;
    PIDKi = ki;
    PIDKd = kd;

    sim?.SetPIDGains(PIDKp, PIDKi, PIDKd);

    // Aktualizacja symulatora
    sim?.Update();

    // Zapis danych procesu do Optix
    Project.Current.GetVariable("Model/Simulator/TankLevel").Value = sim?.TankLevel ?? 0.0;
    Project.Current.GetVariable("Model/Simulator/TankLevelPercent").Value = sim?.TankLevelPercent ?? 0.0;
    Project.Current.GetVariable("Model/Simulator/PumpFlow").Value = sim?.PumpFlow ?? 0.0;
    Project.Current.GetVariable("Model/Simulator/ValvePosition").Value = sim?.ValvePosition ?? 0.0;
    Project.Current.GetVariable("Model/Simulator/NetFlow").Value = sim?.NetFlow ?? 0.0;
    Project.Current.GetVariable("Model/Simulator/AlarmLevel").Value = sim != null ? (int)sim.CurrentAlarm : 0;
    Project.Current.GetVariable("Model/Simulator/AlarmMessage").Value = sim?.AlarmMessage ?? "Not initialized";
    Project.Current.GetVariable("Model/Simulator/PIDSetpoint").Value = sim?.PIDSetpoint ?? 0.0;
    Project.Current.GetVariable("Model/Simulator/ControlMode").Value = sim != null ? (int)sim.CurrentControlMode : 0;

    }

    [ExportMethod]
    public void StartSimulation()
    {
        sim?.Start();
        Log.Info("Simulation started");
    }

    [ExportMethod]
    public void StopSimulation()
    {
        sim?.Stop();
        Log.Info("Simulation stopped");
    }

    [ExportMethod]
    public void ResetSimulation()
    {
        sim?.Reset();
        Log.Info("Simulation reset");
    }

    [ExportMethod]
    public void SetPumpFlow(double flow)
    {
        sim?.SetControlMode(TankSimulator.TankSimulator.ControlMode.Manual);
        sim?.SetPumpFlow(flow);
    }

    [ExportMethod]
    public void SetValvePosition(double position)
    {
        sim?.SetValvePosition(position);
    }

    [ExportMethod]
    public void SetLevel(double setpointLiters)
    {
                sim?.SetPIDSetpoint(setpointLiters);
    }
    [ExportMethod]
    public void SetPIDGains(double kp, double ki, double kd)
    {
                PIDKp = kp;
                PIDKi = ki;
                PIDKd = kd;

        sim?.SetPIDGains(PIDKp, PIDKi, PIDKd);
    }

    [ExportMethod]
    public void EnableAutomaticControl(bool enable)
    {
        if (enable)
        {
            sim?.SetControlMode(TankSimulator.TankSimulator.ControlMode.Automatic);
        }
        else
        {
            sim?.SetControlMode(TankSimulator.TankSimulator.ControlMode.Manual);
        }
    }
         
}
