using Model;
using Model.Entities;
using Net.Protocols.SSP;

namespace Serializer;

public static class EntitySerializer
{
    public static byte[] Serialize(EntityWithMetaData entity)
    {
        using var stream = new MemoryStream();

        ProtoBuf.Serializer.Serialize(stream, Converter.ToDataTransferObject(entity));

        return stream.ToArray();
    }

    public static EntityWithMetaData Deserialize(byte[] bytes)
    {
        var pu = ProtoBuf.Serializer.Deserialize<ProtocolUnit>(bytes);
        return Converter.FromDataTransferObject(pu);
    }
}