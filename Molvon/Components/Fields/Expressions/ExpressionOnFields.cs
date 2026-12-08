using System;
using System.Collections.Generic;
using System.Linq;
using Grasshopper2;
using Grasshopper2.Expressions;
using Grasshopper2.Parameters.Standard;
using Grasshopper2.Types.Fields;
using GrasshopperIO;
using Rhino.Geometry;
namespace Molvon.Components.Fields.Expressions
{
    [IoId("cd035dc6-02d8-4ab5-9a94-647e5ab9ba7f")]
    public sealed class ExpressionOnFields : ScalarField
    {
        private readonly Field[] fields;
        private readonly string[] names;
        private readonly Expression expression;
        public override string Name => "Expression";
        public override string ToString() => Format();
        public ExpressionOnFields(Field[] fields, string[] names, string code)
        {
            if (fields == null || names == null || fields.Length == 0 || fields.Length != names.Length)
                throw new ArgumentException("Each field must have a variable name.");
            var unique = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < fields.Length; i++)
            {
                if (fields[i] == null)
                    throw new ArgumentException("Field inputs must not be null.");
                if (!names[i].IsVariableName(out _) || !unique.Add(names[i]))
                    throw new ArgumentException("Field variable names must be unique identifiers, such as a, b or field1.");
            }
            expression = Expression.TryCreate(code, out string message);
            if (expression == null)
                throw new ArgumentException(message);
            string[] missing = expression.Undeclareds.Where(name => !unique.Contains(name)).ToArray();
            if (missing.Length > 0)
                throw new ArgumentException("No field input is named: " + string.Join(", ", missing) + ".");
            this.fields = (Field[])fields.Clone();
            this.names = (string[])names.Clone();
        }
        public ExpressionOnFields(IReader reader) : this(reader.StorableArray<Field>("Fields"), reader.StringArray("Names"), reader.String("Expression")) { }
        public override void Store(IWriter writer)
        {
            writer.StorableArray("Fields", fields);
            writer.StringArray("Names", names);
            writer.String("Expression", expression.UserCode);
        }
        public override double ScalarAt(Point3d point)
        {
            var resolver = Resolver.Empty;
            for (int i = 0; i < fields.Length; i++)
                resolver = resolver.Append(names[i], fields[i].ScalarAt(point));
            return NumberLikeData.ToDouble(expression.Evaluate(resolver), out double result) ? result : double.NaN;
        }
    }
}
