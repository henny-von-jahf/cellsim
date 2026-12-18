namespace CellSim.Domain;
public class UserEquipment
{
    public int Id { get; }
    public Position Position { get; private set; }
    public Cell? ServingCell { get; private set; }

    public UserEquipment(int id, Position start)
    {
        Id = id;
        Position = start;
    }

    public void MoveTo(Position newPosition) => Position = newPosition;
    public void AttachTo(Cell cell) => ServingCell = cell;

    public void Detach() => ServingCell = null;
 
}