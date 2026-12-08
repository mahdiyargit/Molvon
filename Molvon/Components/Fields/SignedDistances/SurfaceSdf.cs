using Grasshopper2.Extensions;
using GrasshopperIO;
using Rhino.Geometry;
namespace Molvon.Components.Fields.SignedDistances
{
    [IoId("b154b159-d82e-4909-87f2-0edc7e81cf3e")]
    public sealed class SurfaceSdf : SdfField
    {
        private readonly Brep shape;
        private readonly bool closed;
        public override string Name => closed ? "Surface SDF" : "Surface Distance Field";
        public SurfaceSdf(Brep shape)
        {
            this.shape = shape;
            closed = shape.IsSolid;
        }
        public SurfaceSdf(IReader reader) : this((Brep)reader.CommonObject("Surface")) { }
        public override void Store(IWriter writer) => writer.CommonObject("Surface", shape);
        public override double Sample(Point3d point, out Point3d closest, bool includeClosest = true, bool signed = true)
        {
            closest = shape.ClosestPoint(point);
            double distance = point.DistanceTo(closest);
            return signed && closed && shape.IsPointInside(point, 0.001, false) ? -distance : distance;
        }
    }
}
