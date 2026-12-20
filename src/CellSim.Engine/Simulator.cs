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
    

} 
