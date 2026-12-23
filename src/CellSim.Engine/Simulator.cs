using CellSim.Domain;
namespace CellSim.Engine;

public class Simulator
{
    private readonly List<Cell> _cells;
    private readonly List<UserEquipment> _users;
    private readonly SignalModel _signalModel;
    private readonly HandoverPolicy _handoverPolicy;
    private readonly Random _random;
    private readonly double _areaSize;
    private readonly double _maxStep;

    public int Handovers { get; private set; }
    public int DroppedCalls { get; private set; }

    public Simulator(
        List<Cell>cells, 
        List<UserEquipment> users,
        SignalModel signalModel,
        HandoverPolicy handoverPolicy,
        double areaSize, 
        double maxStep,
        int seed)
    {
        _cells = cells;
        _users = users;
        _signalModel = signalModel;
        _handoverPolicy = handoverPolicy;
        _areaSize = areaSize;
        _maxStep = maxStep;
        _random = new Random(seed);
    }

    private void MoveRandomly(UserEquipment ue)
    {
        double dx = (_random.NextDouble() * 2 - 1) * _maxStep;
        double dy = (_random.NextDouble() * 2 - 1) * _maxStep;

        double newX = Math.Clamp(ue.Position.X + dx, 0, _areaSize);
        double newY = Math.Clamp(ue.Position.Y + dy, 0, _areaSize);

        ue.MoveTo(new Position(newX, newY));
    }
     

public void Step()
    {
        foreach (var ue in _users)
        {
            MoveRandomly(ue); 
            UpdateConnection(ue);
        }
    }

    private void UpdateConnection(UserEquipment ue)
    {
        Cell best = _cells
        .OrderByDescending(c => _signalModel.ReceivedPowerDbm(c, ue.Position))
        .First();

        if (ue.ServingCell == null)
        {
            if (best.TryConnect())
            ue.AttachTo(best); 
            else
            DroppedCalls++;
            return;
        }

        if (best == ue.ServingCell) return; 

        double currentSignal = _signalModel.ReceivedPowerDbm(ue.ServingCell, ue.Position);
        double bestSignal = _signalModel.ReceivedPowerDbm(best, ue.Position);

        if (!_handoverPolicy.ShouldHandover(currentSignal, bestSignal)) return; 

        if (best.TryConnect())
        {
       ue.ServingCell.Disconnect(); 
       ue.AttachTo(best);
       Handovers++;
        }
    }
}