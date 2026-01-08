public class Seat : Entity
{
    public required int Row { get; set; }

    public required int Number { get; set; }

    public required Guid CategoryId { get; set; }

    public required Status Status { get; set; }

}