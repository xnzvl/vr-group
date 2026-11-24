using Model;
using Model.Entities;
using Net.Protocols.SSP;

namespace Serializer;

public static class Converter
{
    private static EntityIsActive ToDataTransferObject(Activity activity)
    {
        return activity switch
        {
            Activity.Unspecified => EntityIsActive.EntityIsActiveUnspecified,
            Activity.Active => EntityIsActive.EntityIsActiveActive,
            Activity.Deactivated => EntityIsActive.EntityIsActiveDeactivated,
            _ => throw new ArgumentOutOfRangeException(nameof(activity), activity, null)
        };
    }

    private static Activity FromDataTransferObject(EntityIsActive isActive)
    {
        return isActive switch
        {
            EntityIsActive.EntityIsActiveUnspecified => Activity.Unspecified,
            EntityIsActive.EntityIsActiveActive => Activity.Active,
            EntityIsActive.EntityIsActiveDeactivated => Activity.Deactivated,
            _ => throw new ArgumentOutOfRangeException(nameof(isActive), isActive, null)
        };
    }

    private static EntityIsMoving ToDataTransferObject(StateOfMotion stateOfMotion)
    {
        return stateOfMotion switch
        {
            StateOfMotion.Unspecified => EntityIsMoving.EntityIsMovingUnspecified,
            StateOfMotion.Stationary => EntityIsMoving.EntityIsMovingStationary,
            StateOfMotion.Moving => EntityIsMoving.EntityIsMovingMoving,
            _ => throw new ArgumentOutOfRangeException(nameof(stateOfMotion), stateOfMotion, null)
        };
    }

    private static StateOfMotion FromDataTransferObject(EntityIsMoving isMoving)
    {
        return isMoving switch
        {
            EntityIsMoving.EntityIsMovingUnspecified => StateOfMotion.Unspecified,
            EntityIsMoving.EntityIsMovingStationary => StateOfMotion.Stationary,
            EntityIsMoving.EntityIsMovingMoving => StateOfMotion.Moving,
            _ => throw new ArgumentOutOfRangeException(nameof(isMoving), isMoving, null)
        };
    }

    public static ProtocolUnit ToDataTransferObject(EntityWithMetaData entityData)
    {
        var entity = entityData.Entity;
        var metaData = entityData.MetaData;

        return new ProtocolUnit
        {
            Header = new PUHeader
            {
                ProtocolVersion = ProtocolVersion.ProtocolVersionSsp10,
                PuType = PUType.PuTypeEntityStateUpdate,
                Exercise = metaData.ExerciseId
            },
            EntityStateUpdate = new EntityStateUpdate
            {
                EntityId = new SimulationAddressRecord
                {
                    EntityNumber = entity.Id,
                    SimhostNumber = metaData.HostId
                },
                IsActive = ToDataTransferObject(entity.Activity),
                IsMoving = ToDataTransferObject(entity.StateOfMotion),
                EntityPosition = new VectorRecord
                {
                    X = entity.Position.X,
                    Y = entity.Position.Y,
                    Z = entity.Position.Z
                },
                EntityVelocity = new VectorRecord
                {
                    X = entity.Velocity.X,
                    Y = entity.Velocity.Y,
                    Z = entity.Velocity.Z
                },
                Marking = entity.Marking
            }
        };
    }

    public static EntityWithMetaData FromDataTransferObject(ProtocolUnit protocolUnit)
    {
        var esu = protocolUnit.EntityStateUpdate;

        return new EntityWithMetaData
        {
            MetaData = new EntityMetaData
            {
                HostId = esu.EntityId.SimhostNumber,
                ExerciseId = protocolUnit.Header.Exercise,
            },
            Entity = new Entity
            {
                Id = esu.EntityId.EntityNumber,
                Activity = FromDataTransferObject(esu.IsActive),
                StateOfMotion = FromDataTransferObject(esu.IsMoving),
                Position = new Vector3D
                {
                    X = esu.EntityPosition.X,
                    Y = esu.EntityPosition.Y,
                    Z = esu.EntityPosition.Z
                },
                Velocity = new Vector3D
                {
                    X = esu.EntityVelocity.X,
                    Y = esu.EntityVelocity.Y,
                    Z = esu.EntityVelocity.Z
                },
                Marking = esu.Marking
            }
        };
    }
}