using System;
using Grasshopper2.Extensions;
using GrasshopperIO;
using Rhino.Geometry;
namespace Molvon.Components.Fields.SignedDistances
{
    [IoId("ecd41ac4-ad8e-472f-88af-7c9a9919abdc")]
    public sealed class CapsuleSdf : SdfField
    {
        private readonly Line rail;
        private readonly double radius;
        public override string Name => "Capsule SDF";
        public CapsuleSdf(Line rail, double radius)
        {
            this.rail = rail;
            this.radius = Math.Abs(radius);
        }
        public CapsuleSdf(IReader reader) : this(reader.Line("Rail"), reader.Number64("Radius")) { }
        public override void Store(IWriter writer) { writer.Line("Rail", rail); writer.Number64("Radius", radius); }
        public override double Sample(Point3d point, out Point3d closest, bool includeClosest = true, bool signed = true)
        {
            closest = Point3d.Unset;
            var center = rail.ClosestPoint(point, true);
            var direction = point - center;
            double length = direction.Length;
            if (includeClosest) closest = center + (length == 0 ? new Plane(rail.From, rail.Direction).XAxis * radius : direction * (radius / length));
            double distance = length - radius;
            return signed ? distance : Math.Abs(distance);
        }
    }
}
