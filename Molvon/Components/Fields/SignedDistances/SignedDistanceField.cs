using System;
using Grasshopper2.Components;
using Grasshopper2.Parameters;
using Grasshopper2.Types.Fields;
using Grasshopper2.UI;
using GrasshopperIO;
namespace Molvon.Components.Fields.SignedDistances
{
    [IoId("12094dd3-583a-4e78-b71a-aeac73c427ce")]
    public sealed class SignedDistanceField : Component
    {
        public SignedDistanceField() : base(new Nomen("Signed Distance Field", "Create a signed distance field from a shape.", "Molvon", "Field")) { }
        public SignedDistanceField(IReader reader) : base(reader) { }
        protected override void AddInputs(InputAdder inputs)
        {
            inputs.AddGeneric("Shape", "Sh", "Shape to measure distances to. Allowed types are point, curve, plane, sphere, tube, box, surface and mesh.");
            inputs.AddField("Offset", "Of", "Optional offset distance, evaluated at the closest point.", requirement: Requirement.MayBeMissing).Hint = new UiNumber(2, 0m, -100m, 100m);
        }
        protected override void AddOutputs(OutputAdder outputs)
        {
            outputs.AddField("Signed Distance Field", "Fl", "Field representing signed distances to the shape.");
        }
        protected override void Process(IDataAccess access)
        {
            access.GetItem(0, out object shape);
            access.GetItem(1, out Field offset);
            try
            {
                access.SetItem(0, SdfFactory.Create(shape, offset));
            }
            catch (ArgumentException error)
            {
                access.AddError("Invalid input.", error.Message);
            }
        }
    }
}
