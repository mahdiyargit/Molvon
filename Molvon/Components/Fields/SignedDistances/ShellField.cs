using System;
using Grasshopper2.Extensions;
using Grasshopper2.Types.Fields;
using Grasshopper2.Types.Fields.Standard;
using GrasshopperIO;
using Rhino.Geometry;
namespace Molvon.Components.Fields.SignedDistances
{
    [IoId("6fe231e6-9fa4-4837-bce7-785e175e633e")]
    public sealed class ShellField : ScalarField
    {
        private readonly SdfField source;
        private readonly Field offset;
        public override string Name
        {
            get
            {
                if (offset is ConstantScalarField constant) return constant.Constant > 0 ? source.Name.Replace(" Distance Field", " SDF") : source.Name.Replace(" SDF", " Distance Field");
                return source.Name.Replace(" SDF", " Offset Field").Replace(" Distance Field", " Offset Field");
            }
        }
        public override string ToString() => Format();
        public override string Format() => FormatLabel + " offset:" + (offset is ConstantScalarField ? offset.Format() : offset.Name);
        public ShellField(SdfField source, Field offset)
        {
            this.source = source ?? throw new ArgumentNullException(nameof(source));
            this.offset = offset ?? throw new ArgumentNullException(nameof(offset));
        }
        public ShellField(IReader reader) : this(reader.Storable<SdfField>("Source"), reader.Storable<Field>("Offset")) { }
        public override void Store(IWriter writer) { writer.Storable("Source", source); writer.Storable("Offset", offset); }
        public override double ScalarAt(Point3d point)
        {
            if (offset is ConstantScalarField constant) return source.Sample(point, out _, false, false) - constant.Constant;
            double distance = source.Sample(point, out Point3d closest, true, false);
            if (!closest.IsValid) return double.NaN;
            return distance - offset.ScalarAt(closest);
        }
    }
}
