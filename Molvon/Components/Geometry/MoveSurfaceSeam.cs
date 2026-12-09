using System.Collections.Generic;
using System;
using Grasshopper2.Components;
using Grasshopper2.Interop;
using Grasshopper2.Parameters.Standard;
using Grasshopper2.Parameters;
using Grasshopper2.Types.Shapes;
using Grasshopper2.UI;
using GrasshopperIO;
using Rhino.Geometry;
namespace Molvon.Components.Geometry
{
    [IoId("d712567a-dd91-4668-ae56-b2d053d6ea6b")]
    public sealed class MoveSurfaceSeam : Component, IPinCushion
    {
        public MoveSurfaceSeam() : base(new Nomen("Move Surface Seam", "Move the seam of a closed surface.", "Molvon", "Geometry")) {}
        public MoveSurfaceSeam(IReader reader) : base(reader) {}
        IEnumerable<Guid> IPinCushion.SupportedPins
        {
            get
            {
                yield return AbsoluteTolerancePin.Id;
            }
        }
        protected override void AddInputs(InputAdder inputs)
        {
            inputs.AddSurface("Surface", "Sf", "Surface to adjust.").Set(SurfaceParameter.CreateStandardSurface(4.0, 6, 2));
            inputs.AddSurfaceLocus("Locus", "Lc", "Surface locus for the new seam.").Set(SurfaceLocus.FromNormalised(new Point2d(0.5, 0.5)));
        }
        protected override void AddOutputs(OutputAdder outputs)
        {
            outputs.AddSurface("Surface", "Sf", "Adjusted surface.");
            outputs.AddPoint("Seam", "Pt", "Seam point.");
        }
        protected override void Process(IDataAccess access)
        {
            access.GetItem(0, out object obj);
            access.GetItem(1, out SurfaceLocus locus);
            switch (obj)
            {
                case Tube tube:
                    {
                        if (!tube.Plane.IsValid)
                        {
                            access.AddError("Invalid Tube", "The tube must have a valid base plane.");
                            return;
                        }
                        if (!locus.ResolveToParameter(tube, out var around, out _) || double.IsInfinity(around) || double.IsNaN(around))
                        {
                            access.AddError("Invalid Locus", "Locus could not be resolved.");
                            return;
                        }
                        var plane = tube.Plane;
                        plane.Rotate(around % (2.0 * Math.PI), plane.ZAxis, plane.Origin);
                        var adjusted = tube.WithPlane(plane);
                        access.SetItem(0, adjusted);
                        access.SetItem(1, adjusted.PointAt(0.0, 0.0));
                        return;
                    }
                case Sphere sphere:
                    {
                        if (!locus.ResolveToParameter(sphere, out var longitude, out _))
                        {
                            access.AddError("Invalid Locus", "Locus could not be resolved.");
                            return;
                        }
                        var plane = sphere.EquatorialPlane;
                        if (!plane.Rotate(longitude % (2.0 * Math.PI), plane.ZAxis, plane.Origin))
                        {
                            access.AddError("Failed Seam", "The sphere seam could not be moved.");
                            return;
                        }
                        var adjusted = new Sphere(plane, sphere.Radius);
                        access.SetItem(0, adjusted);
                        access.SetItem(1, adjusted.PointAt(0.0, 0.0));
                        return;
                    }
            }
            double u, v;
            Brep result;
            switch (SurfaceBroker.CastOrConvert(obj, out var surface, out var brep, out _))
            {
                case SurfaceLikeType.Surf:
                    {
                        if (!locus.ResolveToParameter(surface, out u, out v))
                        {
                            access.AddError("Invalid Locus", "Locus could not be resolved.");
                            return;
                        }
                        result = surface is BrepFace face ? face.DuplicateFace(false) : surface.ToBrep();
                        break;
                    }
                case SurfaceLikeType.Brep:
                    {
                        if (brep.Faces.Count != 1)
                        {
                            access.AddError("Invalid Surface", "Input must contain a single surface face.");
                            return;
                        }
                        if (!locus.ResolveToParameter(brep, out u, out v, out _))
                        {
                            access.AddError("Failed Locus", "Surface locus cannot be resolved to a valid face (u,v) coordinate.");
                            return;
                        }
                        result = brep.Faces[0].DuplicateFace(false);
                        break;
                    }
                case SurfaceLikeType.SubD:
                    {
                        access.AddError("Invalid Input", "SubDs do not have U and V domains and can therefore not be used as an input.");
                        return;
                    }
                default:
                    {
                        access.AddError("Invalid Input", "Input could not be converted into a surface.");
                        return;
                    }
            }
            if (result == null || !result.IsValid || result.Faces.Count != 1)
            {
                access.AddError("Invalid Surface", "Input must resolve to a single valid surface face.");
                return;
            }
            var resultFace = result.Faces[0];
            bool closedU = resultFace.IsClosed(0), closedV = resultFace.IsClosed(1);
            if (!closedU && !closedV)
            {
                access.AddError("Open surface.", "The surface must be closed to adjust its seam.");
                return;
            }
            access.GetTolerance(out double tolerance);
            for (int direction = 0; direction < 2; direction++)
            {
                bool closed = direction == 0 ? closedU : closedV;
                double parameter = direction == 0 ? u : v;
                if (!closed || !resultFace.Domain(direction).IncludesParameter(parameter, true)) continue;
                result = Brep.ChangeSeam(resultFace, direction, parameter, tolerance);
                if (result == null || !result.IsValid || result.Faces.Count != 1)
                {
                    access.AddError("Failed Seam", "The seam could not be moved to a single valid surface face.");
                    return;
                }
                resultFace = result.Faces[0];
            }
            var seamPoint = resultFace.PointAt(resultFace.Domain(0).T0, resultFace.Domain(1).T0);
            access.SetItem(0, result);
            access.SetItem(1, seamPoint);
        }
    }
}
