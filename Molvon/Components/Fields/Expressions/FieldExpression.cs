using System;
using Grasshopper2.Components;
using Grasshopper2.Extensions;
using Grasshopper2.Parameters;
using Grasshopper2.Parameters.Standard;
using Grasshopper2.Types.Fields;
using Grasshopper2.UI;
using Grasshopper2.Undo;
using GrasshopperIO;
using Molvon.Components.Fields.SignedDistances;
using Rhino.Geometry;
namespace Molvon.Components.Fields.Expressions
{
    [IoId("d7340170-a89d-4edc-9217-e0df167563d5")]
    public sealed class FieldExpression : Component
    {
        public FieldExpression() : base(new Nomen("Expression Field", "Apply an expression to the scalar values of fields.", "Molvon", "Field")) { }
        public FieldExpression(IReader reader) : base(reader) { }
        protected override void AddInputs(InputAdder inputs)
        {
            inputs.AddText("Expression", "Ex", "Expression to evaluate.").Set("max(b,-a)");
            inputs.AddField("First Field", "a", "First field for expression.").Set(new SphereSdf(new Sphere(new Point3d(-0.6, -0.6, 1.0), 0.9)));
            inputs.AddField("Second Field", "b", "Second field for expression.").Set(new BoxSdf(new Box(new Plane(new Point3d(0.5, 0.5, 1.0), Vector3d.ZAxis), new Interval(-1.2, 1.2), new Interval(-1.2, 1.2), new Interval(-0.7, 0.7))));
        }
        protected override void AddOutputs(OutputAdder outputs)
        {
            outputs.AddField("Field", "Fl", "Result of expression as a scalar field.");
        }
        public override bool CanCreateParameter(Side side, int index) => side == Side.Input && index >= 1 && index <= Parameters.InputCount;
        public override bool CanRemoveParameter(Side side, int index) => side == Side.Input && index >= 1 && index < Parameters.InputCount && Parameters.InputCount > 2;
        public override void DoCreateParameter(Side side, int index, ActionList undo) => Parameters.AddInput(new FieldParameter(string.Empty, string.Empty, string.Empty, Access.Item), index, undo);
        public override void VariableParameterMaintenance()
        {
            for (int i = 1; i < Parameters.InputCount; i++)
            {
                var parameter = Parameters.Input(i);
                string ordinal = i.ToEnglishOrdinal();
                parameter.ModifyNameAndInfo(ordinal + " Field", ordinal + " field for expression.");
                if (string.IsNullOrEmpty(parameter.UserName))
                    parameter.UserName = Parameters.CreateUniqueInputName("{0}", "abcdefghijklmnopqrstuvwxyz");
            }
        }
        protected override void Process(IDataAccess access)
        {
            access.GetItem(0, out string code);
            var fields = new Field[Parameters.InputCount - 1];
            var names = new string[fields.Length];
            for (int i = 0; i < fields.Length; i++)
            {
                access.GetItem(i + 1, out fields[i]);
                names[i] = Parameters.Input(i + 1).UserName;
            }
            access.Solution.Token.ThrowIfCancellationRequested();
            try
            {
                access.SetItem(0, new ExpressionOnFields(fields, names, code));
            }
            catch (ArgumentException error)
            {
                access.AddError("Invalid Expression", error.Message);
            }
        }
    }
}
