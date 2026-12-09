using System;
using Grasshopper2.Components;
using Grasshopper2.Types.Functions.Standard;
using Grasshopper2.Types.Functions;
using Grasshopper2.UI;
using GrasshopperIO;
using Rhino.Geometry;
namespace Molvon.Components.Geometry
{
    [IoId("1c5fa6a1-b6f4-49c1-ad4b-965948fd186e")]
    public sealed class PolynomialCurve : Component
    {
        public PolynomialCurve() : base(new Nomen("Curve From Polynomial", "Create a planar curve from a polynomial function.", "Molvon", "Geometry")) {}
        public PolynomialCurve(IReader reader) : base(reader) {}
        protected override void AddInputs(InputAdder inputs)
        {
            inputs.AddPlane("Plane", "Pl", "Plane for the polynomial curve.").Set(Plane.WorldXY);
            inputs.AddFunction("Polynomial Function", "Fp", "Polynomial function.").Set(new PolynomialFunction(-4, 3, 2));
            inputs.AddInterval("Interval", "Iv", "X interval of the polynomial curve.").Set(new Interval(-1, 1));
        }
        protected override void AddOutputs(OutputAdder outputs) => outputs.AddCurve("Curve", "Cr", "Polynomial curve.");
        protected override void Process(IDataAccess access)
        {
            access.GetItem(0, out Plane plane);
            access.GetItem(1, out Function function);
            access.GetItem(2, out Interval interval);
            if (!(function is IPolynomial polynomial))
            {
                access.AddError("Invalid function type.", function == null ? "No polynomial function was supplied." : "Function '" + function.Nomen.Name + "' is not a kind of polynomial.");
                return;
            }
            try { access.SetItem(0, CreateCurve(plane, polynomial.Coefficients, interval)); }
            catch (ArgumentException error) { access.AddError("Invalid polynomial curve.", error.Message); }
        }
        internal static NurbsCurve CreateCurve(Plane plane, double[] coefficients, Interval interval)
        {
            var ordinates = BernsteinOrdinates(coefficients, interval.T0, interval.T1);
            int degree = Math.Max(1, ordinates.Length - 1);
            var points = new Point3d[degree + 1];
            for (int i = 0; i <= degree; i++)
            {
                double fraction = (double)i / degree;
                double x = (1.0 - fraction) * interval.T0 + fraction * interval.T1;
                points[i] = plane.PointAt(x, ordinates[ordinates.Length == 1 ? 0 : i]);
            }
            var curve = NurbsCurve.Create(false, degree, points);
            if (curve == null || !curve.IsValid)
            {
                curve?.Dispose();
                throw new ArgumentException("The polynomial could not be represented as a valid NURBS curve on this interval.");
            }
            return curve;
        }
        internal static double[] BernsteinOrdinates(double[] coefficients, double start, double end)
        {
            if (!new Interval(start, end).IsValid || start == end)
                throw new ArgumentException("Supply a finite interval with distinct endpoints.");
            if (coefficients == null || coefficients.Length == 0)
                throw new ArgumentException("Supply polynomial coefficients, ordered from constant term to highest degree.");
            int degree = coefficients.Length - 1;
            // Only exact zero coefficients are removed: small terms still define the degree.
            while (degree > 0 && coefficients[degree] == 0.0) degree--;
            // Horner's rule in the Bernstein basis, with x(t) = start*(1-t) + end*t.
            var ordinates = new double[degree + 1];
            ordinates[0] = coefficients[degree];
            for (int order = 1; order <= degree; order++)
            {
                double coefficient = coefficients[degree - order];
                for (int i = order; i >= 0; i--)
                {
                    double fraction = (double)i / order;
                    double left = i < order ? ((1.0 - fraction) * start) * ordinates[i] : 0.0;
                    double right = i > 0 ? (fraction * end) * ordinates[i - 1] : 0.0;
                    ordinates[i] = left + right + coefficient;
                }
            }
            return ordinates;
        }
    }
}
