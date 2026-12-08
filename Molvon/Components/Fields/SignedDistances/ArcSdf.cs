using Grasshopper2.Extensions;
using GrasshopperIO;
using Rhino.Geometry;
namespace Molvon.Components.Fields.SignedDistances
{
    [IoId("ab91c426-751c-459a-bd5b-4b26dfc54074")]
    public sealed class ArcSdf : SdfField
    {
        private readonly Arc shape;
        public override string Name => "Arc Distance Field";
        public ArcSdf(Arc shape) => this.shape = shape;
        public ArcSdf(IReader reader) : this(reader.Arc("Shape")) { }
        public override void Store(IWriter writer) => writer.Arc("Shape", shape);
        public override double Sample(Point3d point, out Point3d closest, bool includeClosest = true, bool signed = true)
        {
            closest = shape.ClosestPoint(point);
            return point.DistanceTo(closest);
        }
    }
}
