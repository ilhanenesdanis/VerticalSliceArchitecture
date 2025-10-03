
namespace VerticalSliceArchitecture.API.Domain;

public sealed class GameConsole
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public string Manufacturer { get; set; } = default!;
    public ICollection<Game>? Games { get; set; }
}
