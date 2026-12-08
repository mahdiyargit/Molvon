using Grasshopper2.Types.Fields;
using Rhino.Geometry;
namespace Molvon.Components.Fields.SignedDistances
{
    public abstract class SdfField : ScalarField
    {
        public override string ToString() => Format();
        public override string Format() => FormatLabel;
        public override double ScalarAt(Point3d point) => Sample(point, out _, false);
        public abstract double Sample(Point3d point, out Point3d closest, bool includeClosest = true, bool signed = true);
    }
}
