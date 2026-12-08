using Grasshopper2.Extensions;
using GrasshopperIO;
using Rhino.Geometry;
namespace Molvon.Components.Fields.SignedDistances
{
    [IoId("3a9114c5-9f07-4d68-b96a-129d3fd2ccc8")]
    public sealed class MeshSdf : SdfField
    {
        private readonly Mesh shape;
        private readonly bool closed;
        public override string Name => closed ? "Mesh SDF" : "Mesh Distance Field";
        public MeshSdf(Mesh shape)
        {
            this.shape = shape;
            closed = shape.IsClosed;
        }
        public MeshSdf(IReader reader) : this((Mesh)reader.CommonObject("Mesh")) { }
        public override void Store(IWriter writer) => writer.CommonObject("Mesh", shape);
        public override double Sample(Point3d point, out Point3d closest, bool includeClosest = true, bool signed = true)
        {
            closest = shape.ClosestPoint(point);
            double distance = point.DistanceTo(closest);
            return signed && closed && shape.IsPointInside(point, 0.001, false) ? -distance : distance;
        }
    }
}
