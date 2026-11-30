using Brutal.Numerics;

public sealed class MeshBounds
{
    float3 Min{get;}
    float3 Max{get;}

    public float3 Center => (Min+Max) * 0.5f;

    public float3 Size => Max-Min;

    public float Radius
    {
        get
        {
            var halfSize = Size * 0.5f;

            return MathF.Sqrt(
                halfSize.X * halfSize.X +
                halfSize.Y * halfSize.Y +
                halfSize.Z * halfSize.Z
            );
        }
    }

    private MeshBounds (float3 min, float3 max)
    {
        Min = min;
        Max = max;
    }

    public static MeshBounds Calculate (MeshData mesh)
    {
        if(mesh.Vertices.Length == 0) throw new ArgumentException("Cannot calculate bounds of an empty mesh");

        var min = mesh.Vertices[0].Position;
        var max = mesh.Vertices[0].Position;

        foreach(var vertex in mesh.Vertices)
        {
            var p = vertex.Position;

            min = new float3
            (
                MathF.Min(p.X, min.X),
                MathF.Min(p.Y, min.Y),
                MathF.Min(p.Z, min.Z)
            );

            max = new float3(
                MathF.Max(p.X, max.X),
                MathF.Max(p.Y, max.Y),
                MathF.Max(p.Z, max.Z)
            );
        }

        return new MeshBounds(min, max);
    }

    
}