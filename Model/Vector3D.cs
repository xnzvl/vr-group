namespace Model;

public readonly record struct Vector3D
{
    public double X { get; init; }
    public double Y { get; init; }
    public double Z { get; init; }

    public Vector3D(double x, double y, double z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    public static Vector3D operator +(Vector3D left, Vector3D right)
    {
        return new Vector3D
        {
            X = left.X + right.X,
            Y = left.Y + right.Y,
            Z = left.Z + right.Z,
        };
    }

    public static Vector3D operator *(Vector3D v, double scale)
    {
        return new Vector3D
        {
            X = v.X * scale,
            Y = v.Y * scale,
            Z = v.Z * scale
        };
    }
}