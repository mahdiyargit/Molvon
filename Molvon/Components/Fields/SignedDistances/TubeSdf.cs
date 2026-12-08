using System;
using System.Collections.Generic;
using Grasshopper2.Extensions;
using Grasshopper2.Types.Shapes;
using GrasshopperIO;
using Rhino.Geometry;
namespace Molvon.Components.Fields.SignedDistances
{
    [IoId("fe3255c8-3fc8-45a6-b5b8-0d2fa4c3a28c")]
    public sealed class TubeSdf : SdfField
    {
        private readonly Tube tube;
        private readonly Line[] edges;
        private readonly double height, direction;
        public override string Name => tube.IsShell || height == 0 ? "Tube Distance Field" : "Tube SDF";
        public TubeSdf(Tube tube)
        {
            this.tube = tube;
            height = Math.Abs(tube.Height);
            direction = tube.Height < 0 ? -1 : 1;
            double r1 = tube.Radius1, r2 = tube.Radius2, i1 = tube.Radius1Inner, i2 = tube.Radius2Inner;
            var lines = new List<Line>(4);
            if (height == 0) lines.Add(Edge(tube.IsShell ? Math.Min(r1, r2) : Math.Min(i1, i2), 0, Math.Max(r1, r2), 0));
            else
            {
                lines.Add(Edge(r1, 0, r2, height));
                if (!tube.IsShell)
                {
                    lines.Add(Edge(i1, 0, r1, 0));
                    lines.Add(Edge(r2, height, i2, height));
                    if (i1 > 0 && i2 > 0) lines.Add(Edge(i1, 0, i2, height));
                    else if (i1 > 0) lines.Add(Edge(i1, 0, 0, height * (i1 / (r1 - r2))));
                    else if (i2 > 0) lines.Add(Edge(0, height * ((tube.Wall - r1) / (r2 - r1)), i2, height));
                }
            }
            edges = lines.ToArray();
        }
        public TubeSdf(IReader reader) : this(reader.Tube("Tube")) { }
        public override void Store(IWriter writer) => writer.Tube("Tube", tube);
        private static Line Edge(double r1, double z1, double r2, double z2) => new Line(new Point3d(r1, z1, 0), new Point3d(r2, z2, 0));
        public override double Sample(Point3d point, out Point3d closest, bool includeClosest = true, bool signed = true)
        {
            closest = Point3d.Unset;
            var delta = point - tube.Plane.Origin;
            double x = delta * tube.Plane.XAxis, y = delta * tube.Plane.YAxis, z = direction * (delta * tube.Plane.ZAxis), radius = Math.Sqrt(x * x + y * y);
            double squared = double.PositiveInfinity, closestRadius = 0, closestHeight = 0;
            foreach (var edge in edges)
            {
                double dx = edge.To.X - edge.From.X, dz = edge.To.Y - edge.From.Y, px = radius - edge.From.X, pz = z - edge.From.Y;
                double length = dx * dx + dz * dz, parameter = length == 0 ? 0 : Math.Max(0, Math.Min(1, (px * dx + pz * dz) / length));
                px -= parameter * dx;
                pz -= parameter * dz;
                double candidate = px * px + pz * pz;
                if (candidate < squared)
                {
                    squared = candidate;
                    if (includeClosest)
                    {
                        closestRadius = edge.From.X + parameter * dx;
                        closestHeight = edge.From.Y + parameter * dz;
                    }
                }
            }
            if (includeClosest) closest = tube.Plane.PointAt(radius == 0 ? closestRadius : closestRadius * x / radius, radius == 0 ? 0 : closestRadius * y / radius, direction * closestHeight);
            double distance = Math.Sqrt(squared);
            if (!signed || tube.IsShell || height == 0 || z <= 0 || z >= height) return distance;
            double outer = tube.Radius1 + (tube.Radius2 - tube.Radius1) * (z / height), inner = Math.Max(0, outer - tube.Wall);
            return radius < outer && (inner == 0 || radius > inner) ? -distance : distance;
        }
    }
}
