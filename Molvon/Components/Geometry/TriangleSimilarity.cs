using System.Collections.Generic;
using System;
using Grasshopper2.Components;
using Grasshopper2.Parameters.Standard;
using Grasshopper2.Parameters;
using Grasshopper2.Types.Numeric;
using Grasshopper2.Types.Shapes;
using Grasshopper2.UI;
using GrasshopperIO;
namespace Molvon.Components.Geometry
{
    [IoId("0b1bc7a4-5c23-465d-9608-f494fd4feaf8")]
    public sealed class TriangleSimilarity : Component, IPinCushion
    {
        public TriangleSimilarity() : base(new Nomen("Triangle Similarity", "Test two triangles for similarity and congruence.", "Molvon", "Geometry")) {}
        public TriangleSimilarity(IReader reader) : base(reader) {}
        IEnumerable<Guid> IPinCushion.SupportedPins
        {
            get
            {
                yield return AbsoluteTolerancePin.Id;
                yield return AngularTolerancePin.Id;
            }
        }
        protected override void AddInputs(InputAdder inputs)
        {
            inputs.AddTriangle("First Triangle", "A", "First triangle for similarity comparison.");
            inputs.AddTriangle("Second Triangle", "B", "Second triangle for similarity comparison.");
        }
        protected override void AddOutputs(OutputAdder outputs)
        {
            outputs.AddBoolean("Similar", "Sm", "True if the triangles are similar within tolerance.");
            outputs.AddBoolean("Congruent", "Cg", "True if the triangles are congruent within tolerance.");
        }
        protected override void Process(IDataAccess access)
        {
            access.GetItem(0, out Triangle first);
            access.GetItem(1, out Triangle second);
            if (!first.IsValid || first.IsDegenerate || !second.IsValid || second.IsDegenerate)
            {
                access.AddError("Invalid Triangle", "Both triangles must be valid and non-degenerate.");
                return;
            }
            access.GetTolerance(out double absoluteTolerance);
            access.GetTolerance(out Angle angularTolerance);
            bool congruent = AreTrianglesCongruent(first, second, absoluteTolerance);
            bool similar = congruent || AreTrianglesSimilar(first, second, angularTolerance.Radians);
            access.SetItem(0, similar);
            access.SetItem(1, congruent);
        }
        public static bool AreTrianglesSimilar(Triangle first, Triangle second, double angleTolerance)
        {
            return MatchSorted(
                new[] { first.AngleA.Radians, first.AngleB.Radians, first.AngleC.Radians },
                new[] { second.AngleA.Radians, second.AngleB.Radians, second.AngleC.Radians },
                angleTolerance);
        }
        public static bool AreTrianglesCongruent(Triangle first, Triangle second, double tolerance)
        {
            return MatchSorted(
                new[] { first.AB.Length, first.BC.Length, first.CA.Length },
                new[] { second.AB.Length, second.BC.Length, second.CA.Length },
                tolerance);
        }
        private static bool MatchSorted(double[] first, double[] second, double tolerance)
        {
            Array.Sort(first);
            Array.Sort(second);
            for (int i = 0; i < first.Length; i++)
                if (Math.Abs(first[i] - second[i]) > tolerance)
                    return false;
            return true;
        }
    }
}
