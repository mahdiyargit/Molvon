using System;
using Grasshopper2.Extensions;
using GrasshopperIO;
using Rhino.Geometry;
namespace Molvon.Components.Fields.SignedDistances
{
    [IoId("305fe5e4-f908-4c58-a613-f05e8a62a9d7")]
    public sealed class TorusSdf : SdfField
    {
        private readonly Circle rail;
        private readonly double radius;
        public override string Name => "Torus SDF";
        public TorusSdf(Circle rail, double radius)
        {
            this.rail = rail;
            this.radius = radius;
        }
        public TorusSdf(IReader reader) : this(reader.Circle("Rail"), reader.Number64("Radius")) { }
        public override void Store(IWriter writer) { writer.Circle("Rail", rail); writer.Number64("Radius", radius); }
        public override double Sample(Point3d point, out Point3d closest, bool includeClosest = true, bool signed = true)
        {
            closest = Point3d.Unset;
            var d = point - rail.Center;
            double x = d * rail.Plane.XAxis, y = d * rail.Plane.YAxis, z = d * rail.Plane.ZAxis, radial = Math.Sqrt(x * x + y * y);
            double u = radial - rail.Radius, length = Math.Sqrt(u * u + z * z);
            double distance = signed ? length - radius : Math.Abs(length - radius);
            if (!includeClosest) return distance;
            double r = length == 0 ? rail.Radius + radius : rail.Radius + radius * u / length;
            double h = length == 0 ? 0 : radius * z / length;
            if (r < 0)
            {
                r = 0;
                h = (z < 0 ? -1 : 1) * Math.Sqrt(radius * radius - rail.Radius * rail.Radius);
            }
            closest = rail.Plane.PointAt(radial == 0 ? r : r * x / radial, radial == 0 ? 0 : r * y / radial, h);
            return distance;
        }
    }
}
