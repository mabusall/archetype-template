namespace Archetype.Shared.Interfaces;

public interface IConcurrencyAware
{
    [ConcurrencyCheck, MaxLength(50)]
    string ConcurrencyStamp { get; set; }
}
