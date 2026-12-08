using System;
using Grasshopper2.Extensions;
using GrasshopperIO;
using Rhino.Geometry;
namespace Molvon.Components.Fields.SignedDistances
{
    [IoId("5bcbd7db-2af7-44db-8206-c1fd2ea40870")]
    public sealed class PlaneSdf : SdfField
    {
        private readonly Plane shape;
        public override string Name => "Plane Distance Field";
        public PlaneSdf(Plane shape) => this.shape = shape;
        public PlaneSdf(IReader reader) : this(reader.Plane("Shape")) { }
        public override void Store(IWriter writer) => writer.Plane("Shape", shape);
        public override double Sample(Point3d point, out Point3d closest, bool includeClosest = true, bool signed = true)
        {
            double distance = shape.DistanceTo(point);
            closest = includeClosest ? point - distance * shape.Normal : Point3d.Unset;
            return Math.Abs(distance);
        }
    }
}
