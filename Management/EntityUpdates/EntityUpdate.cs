using Model;
using Model.Entities;

namespace Management.EntityUpdates;

public class EntityUpdate
{
    public required Entity Entity { get; init; }
    public required uint HostId { get; init; }
    public required EntityUpdateState State { get; set; }
    public required DateTime Issued { get; init; }
}