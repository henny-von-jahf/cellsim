// masten
namespace CellSim.Domain;

public class Cell
{
    public int Id { get; }
    public Position Position { get; }
    public double TransmitPowerDbm { get; }
    public int Capacity { get; }
    public int ConnectedUsers { get; private set; }
    public Cell(int id, Position position, double transmitPowerDbm, int capacity)
{
    Id = id;
    Position = position;
    TransmitPowerDbm = transmitPowerDbm;
    Capacity = capacity;
}

public bool IsFull=> ConnectedUsers >= Capacity;

public bool TryConnect()
    {
        if (IsFull) return false;
        ConnectedUsers++;
        return true;
    }

    public void Disconnect()
    {
        if (ConnectedUsers > 0) ConnectedUsers--;
    }

    
}

