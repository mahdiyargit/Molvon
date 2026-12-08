using Grasshopper2.Extensions;
using GrasshopperIO;
using Rhino.Geometry;
namespace Molvon.Components.Fields.SignedDistances
{
    [IoId("9cd9ff1c-7b7e-4bf7-aebc-6a07ab2d3a37")]
    public sealed class CircleSdf : SdfField
    {
        private readonly Circle shape;
        public override string Name => "Circle Distance Field";
        public CircleSdf(Circle shape) => this.shape = shape;
        public CircleSdf(IReader reader) : this(reader.Circle("Shape")) { }
        public override void Store(IWriter writer) => writer.Circle("Shape", shape);
        public override double Sample(Point3d point, out Point3d closest, bool includeClosest = true, bool signed = true)
        {
            closest = shape.ClosestPoint(point);
            return point.DistanceTo(closest);
        }
    }
}
