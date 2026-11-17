using Net.Protocols.SSP;

namespace Simulator.Utilities;

public static class VectorRecordExtensions
{
    public static VectorRecord Scale(this VectorRecord v, double s)
    {
        return new VectorRecord
        {
            X = v.X * s,
            Y = v.Y * s,
            Z = v.Z * s
        };
    }

    public static VectorRecord Add(this VectorRecord a, VectorRecord b)
    {
        return new VectorRecord
        {
            X = a.X + b.X,
            Y = a.Y + b.Y,
            Z = a.Z + b.Z
        };
    }
}