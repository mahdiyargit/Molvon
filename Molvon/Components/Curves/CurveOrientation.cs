using Grasshopper2.Components;
using Grasshopper2.Doc;
using Grasshopper2.Parameters.Standard;
using Grasshopper2.UI;
using GrasshopperIO;
using Rhino.Collections;
using Rhino.Geometry;
using Rhino.Geometry.Intersect;
using System;

namespace Molvon.Components.Curves
{
    [IoId("d90177eb-a663-4a29-b960-7825ea6e81b8")]
    public sealed class CurveOrientation : Component
    {
        public CurveOrientation() : base(new Nomen("Curve Orientation", "Determine the orientation of a closed planar curve.", "Molvon", "Curve")) {}
        public CurveOrientation(IReader reader) : base(reader) {}
        protected override void AddInputs(InputAdder inputs)
        {
            inputs.AddCurve("Curve", "Cr", "Curve to examine.");
            inputs.AddPlane("Plane", "Pl", "Plane for orientation test.").Set(Plane.WorldXY);
        }
        protected override void AddOutputs(OutputAdder outputs)
        {
            outputs.AddBoolean("Clockwise", "Cw", "True if the curve is travelling clockwise in the base plane.");
            outputs.AddBoolean("Anti-clockwise", "Aw", "True if the curve is travelling anti-clockwise in the base plane.");
        }
        protected override void Process(IDataAccess access)
        {
            access.GetItem(0, out object obj);
            access.GetItem(1, out Plane plane);
            var curve = CurveBroker.ToRhinoCurve(obj);
            if (curve == null)
            {
                access.AddError("Invalid Input", "Curve input could not be converted into a curve.");
                return;
            }
            if (!curve.IsClosed || !curve.IsPlanar())
            {
                access.SetItem(0, false);
                access.SetItem(1, false);
                access.AddWarning("Invalid Curve", "Orientation requires a closed planar curve.");
                return;
            }
            var orientation = curve.ClosedCurveOrientation(plane);
            access.SetItem(0, orientation == Rhino.Geometry.CurveOrientation.Clockwise);
            access.SetItem(1, orientation == Rhino.Geometry.CurveOrientation.CounterClockwise);
        }
    }
}
