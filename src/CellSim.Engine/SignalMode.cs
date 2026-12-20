using CellSim.Domain;
namespace CellSim.Engine;

public class SignalModel
{
    private const double ReferenceLossDb = 38.0; // Reference loss at 1 meter distance in dB
    public double ReceivedPowerDbm (Cell cell, Position userPosition)
    {
        double distance = Math.Max(1.0, cell.Position.DistanceTo(userPosition)); // Ensure distance is at least 1 meter
        double pathLossDb = ReferenceLossDb + 20 * Math.Log10(distance); 
        return cell.TransmitPowerDbm - pathLossDb;

    }
}