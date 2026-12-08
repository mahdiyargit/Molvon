using System;
using Grasshopper2.Extensions;
using GrasshopperIO;
using Rhino.Geometry;
namespace Molvon.Components.Fields.SignedDistances
{
    [IoId("cc2b59d7-cad2-4058-84ce-997209dc1ed3")]
    public sealed class BoxSdf : SdfField
    {
        private readonly Box shape;
        public override string Name => "Box SDF";
        public BoxSdf(Box shape) => this.shape = shape;
        public BoxSdf(IReader reader) : this(reader.Box("Shape")) { }
        public override void Store(IWriter writer) => writer.Box("Shape", shape);
        public override double Sample(Point3d point, out Point3d closest, bool includeClosest = true, bool signed = true)
        {
            closest = Point3d.Unset;
            var center = shape.Center;
            var d = point - center;
            double x = d * shape.Plane.XAxis, y = d * shape.Plane.YAxis, z = d * shape.Plane.ZAxis;
            double hx = shape.X.Length * 0.5, hy = shape.Y.Length * 0.5, hz = shape.Z.Length * 0.5;
            double qx = Math.Abs(x) - hx, qy = Math.Abs(y) - hy, qz = Math.Abs(z) - hz;
            double a = Math.Max(qx, 0), b = Math.Max(qy, 0), c = Math.Max(qz, 0), inside = Math.Max(qx, Math.Max(qy, qz));
            if (includeClosest)
            {
                double cx = Math.Max(-hx, Math.Min(hx, x)), cy = Math.Max(-hy, Math.Min(hy, y)), cz = Math.Max(-hz, Math.Min(hz, z));
                if (inside < 0)
                {
                    if (qx == inside) cx = x < 0 ? -hx : hx;
                    else if (qy == inside) cy = y < 0 ? -hy : hy;
                    else cz = z < 0 ? -hz : hz;
                }
                closest = center + cx * shape.Plane.XAxis + cy * shape.Plane.YAxis + cz * shape.Plane.ZAxis;
            }
            double distance = Math.Sqrt(a * a + b * b + c * c) + Math.Min(inside, 0);
            return signed ? distance : Math.Abs(distance);
        }
    }
}
