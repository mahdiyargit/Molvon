using Grasshopper2.Extensions;
using GrasshopperIO;
using Rhino.Geometry;
namespace Molvon.Components.Fields.SignedDistances
{
    [IoId("ee4b5abb-2b12-42d7-ad04-4f424e7d0dba")]
    public sealed class CurveSdf : SdfField
    {
        private readonly Curve curve;
        public override string Name => "Curve Distance Field";
        public CurveSdf(Curve curve) => this.curve = curve.DuplicateCurve();
        public CurveSdf(IReader reader) : this((Curve)reader.CommonObject("Curve")) {}
        public override void Store(IWriter writer) => writer.CommonObject("Curve", curve);
        public override double Sample(Point3d point, out Point3d closest, bool includeClosest = true, bool signed = true)
        {
            curve.ClosestPoint(point, out double t);
            closest = curve.PointAt(t);
            return point.DistanceTo(closest);
        }
    }
}
