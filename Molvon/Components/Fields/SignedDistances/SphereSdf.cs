using System;
using Grasshopper2.Extensions;
using GrasshopperIO;
using Rhino.Geometry;
namespace Molvon.Components.Fields.SignedDistances
{
    [IoId("a04383f9-f994-437a-b5ae-089ac022c1e6")]
    public sealed class SphereSdf : SdfField
    {
        private readonly Sphere shape;
        public override string Name => "Sphere SDF";
        public SphereSdf(Sphere shape) => this.shape = shape;
        public SphereSdf(IReader reader) : this(reader.Sphere("Shape")) { }
        public override void Store(IWriter writer) => writer.Sphere("Shape", shape);
        public override double Sample(Point3d point, out Point3d closest, bool includeClosest = true, bool signed = true)
        {
            closest = Point3d.Unset;
            var direction = point - shape.Center;
            double length = direction.Length;
            if (includeClosest) closest = shape.Center + (length == 0 ? shape.EquatorialPlane.XAxis * shape.Radius : direction * (shape.Radius / length));
            double distance = length - shape.Radius;
            return signed ? distance : Math.Abs(distance);
        }
    }
}
