using CellSim.Domain;
namespace CellSim.Engine;

public class HandoverPolicy
{
    public double HysteresisDb { get; }
    public HandoverPolicy(double hysteresisDb = 3.0)
    {
        HysteresisDb = hysteresisDb;
    }

    public bool ShouldHandover(double currentSignalDbm, double candidateSignalDbm)
    {
        return candidateSignalDbm > currentSignalDbm + HysteresisDb;
    }
  
}