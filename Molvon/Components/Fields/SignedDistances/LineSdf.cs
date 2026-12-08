using Grasshopper2.Extensions;
using GrasshopperIO;
using Rhino.Geometry;
namespace Molvon.Components.Fields.SignedDistances
{
    [IoId("ab1ddf67-64b7-42e8-8db4-a5a061e04beb")]
    public sealed class LineSdf : SdfField
    {
        private readonly Line shape;
        public override string Name => "Line Distance Field";
        public LineSdf(Line shape) => this.shape = shape;
        public LineSdf(IReader reader) : this(reader.Line("Shape")) { }
        public override void Store(IWriter writer) => writer.Line("Shape", shape);
        public override double Sample(Point3d point, out Point3d closest, bool includeClosest = true, bool signed = true)
        {
            closest = shape.ClosestPoint(point, true);
            return point.DistanceTo(closest);
        }
    }
}
