using System.Linq;
using Grasshopper2.Components;
using Grasshopper2.Data;
using Grasshopper2.Parameters;
using Grasshopper2.Types.Functions;
using Grasshopper2.Types.Functions.Standard;
using Grasshopper2.UI;
using GrasshopperIO;
using MathNet.Numerics;

namespace Molvon.Components.Mathematics
{
    [IoId("5eb1f3c7-7529-4bdb-b870-94879267cdb0")]
    public sealed class PolynomialRoots : Component
    {
        public PolynomialRoots() : base(new Nomen("Polynomial Roots", "Compute the real and complex roots of a polynomial.", "Molvon", "Math")) {}
        public PolynomialRoots(IReader reader) : base(reader) {}
        protected override void AddInputs(InputAdder inputs) =>
            inputs.AddFunction("Polynomial Function", "Fp", "Polynomial function.").Set(new PolynomialFunction(-4, 3, 2));
        protected override void AddOutputs(OutputAdder outputs)
        {
            outputs.AddNumber("Real roots", "Re", "All the real roots of the polynomial.", Access.Twig);
            outputs.AddComplex("Complex roots", "Cx", "All the complex roots of the polynomial.", Access.Twig);
        }
        protected override void Process(IDataAccess access)
        {
            access.GetItem(0, out Function function);
            if (!(function is IPolynomial polynomial))
            {
                access.AddError("Invalid function type.", function == null ? "No polynomial function was supplied." : "Function '" + function.Nomen.Name + "' is not a kind of polynomial.");
                return;
            }
            var roots = new Polynomial(polynomial.Coefficients).Roots();
            access.SetTwig(0, Garden.TwigFromList(roots.Where(root => root.Imaginary == 0.0).Select(root => root.Real)));
            access.SetTwig(1, Garden.TwigFromList(roots.Where(root => root.Imaginary != 0.0)));
        }
    }
}
