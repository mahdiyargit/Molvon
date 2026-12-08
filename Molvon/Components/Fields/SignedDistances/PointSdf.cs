using Grasshopper2.Extensions;
using GrasshopperIO;
using Rhino.Geometry;
namespace Molvon.Components.Fields.SignedDistances
{
    [IoId("39a3ff70-515c-4c97-9e34-0dd951905a72")]
    public sealed class PointSdf : SdfField
    {
        private readonly Point3d shape;
        public override string Name => "Point Distance Field";
        public PointSdf(Point3d shape) => this.shape = shape;
        public PointSdf(IReader reader) : this(reader.Point3d("Shape")) { }
        public override void Store(IWriter writer) => writer.Point3d("Shape", shape);
        public override double Sample(Point3d point, out Point3d closest, bool includeClosest = true, bool signed = true)
        {
            closest = shape;
            return point.DistanceTo(closest);
        }
    }
}
