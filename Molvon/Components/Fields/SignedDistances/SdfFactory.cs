using System;
using Grasshopper2.Parameters.Standard;
using Grasshopper2.Types.Fields.Standard;
using Grasshopper2.Types.Fields;
using Grasshopper2.Types.Shapes;
using Rhino.Geometry;
namespace Molvon.Components.Fields.SignedDistances
{
    internal static class SdfFactory
    {
        internal static Field Create(object shape, Field offset = null)
        {
            if (shape == null) throw new ArgumentException("A shape is required.");
            if (offset is ConstantScalarField constant && constant.Constant == 0) offset = null;
            if (shape is Rhino.Geometry.Point location) shape = location.Location;
            if (shape is Point3d point)
            {
                double radius = offset == null ? 0 : offset.ScalarAt(point);
                return radius > 0 ? (Field)new SphereSdf(new Sphere(point, radius)) : WithOffset(new PointSdf(point), radius == 0 ? null : new ConstantScalarField(radius));
            }
            if (shape is Plane plane) return WithOffset(new PlaneSdf(plane), offset);
            if (shape is Sphere sphere) return WithOffset(new SphereSdf(sphere), offset);
            if (shape is Box box) return WithOffset(new BoxSdf(box), offset);
            if (shape is BoundingBox bounds) return WithOffset(new BoxSdf(new Box(bounds)), offset);
            if (shape is Tube tube) return WithOffset(new TubeSdf(tube), offset);
            if (shape is Mesh mesh) return WithOffset(new MeshSdf(mesh), offset);
            if (shape is Curve || shape is Line || shape is Circle || shape is Arc || shape is Polyline || shape is Rectangle3d || shape is Triangle) return FromCurve(shape, offset);
            var surface = shape is BrepFace face ? face.DuplicateFace(false) : SurfaceBroker.ToBrep(shape);
            if (surface == null) throw new ArgumentException("The shape is not a supported surface type.");
            return WithOffset(new SurfaceSdf(surface), offset);
        }
        private static Field FromCurve(object shape, Field offset)
        {
            if (shape is Curve curve)
            {
                if (curve is LineCurve) shape = new Line(curve.PointAtStart, curve.PointAtEnd);
                else if (curve.IsClosed && curve.TryGetCircle(out Circle circle, Rhino.RhinoMath.ZeroTolerance)) shape = circle;
                else if (curve is ArcCurve arc) shape = arc.Arc;
            }
            if (offset is ConstantScalarField radius && radius.Constant > 0)
            {
                if (shape is Line axis) return new CapsuleSdf(axis, radius.Constant);
                if (shape is Circle circle) return new TorusSdf(circle, radius.Constant);
            }
            if (shape is Line line) return WithOffset(new LineSdf(line), offset);
            if (shape is Circle ring) return WithOffset(new CircleSdf(ring), offset);
            if (shape is Arc arcShape) return WithOffset(new ArcSdf(arcShape), offset);
            return WithOffset(new CurveSdf(CurveBroker.ToRhinoCurve(shape)), offset);
        }
        private static Field WithOffset(SdfField field, Field offset) => offset == null ? (Field)field : new ShellField(field, offset);
    }
}
