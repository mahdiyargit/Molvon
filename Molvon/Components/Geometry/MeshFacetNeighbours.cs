using System.Collections.Generic;
using Grasshopper2.Components;
using Grasshopper2.Data;
using Grasshopper2.Parameters;
using Grasshopper2.UI;
using GrasshopperIO;
using Rhino.Geometry;
namespace Molvon.Components.Geometry
{
    [IoId("304120b7-cd82-4301-b319-e66b1160b279")]
    public sealed class MeshFacetNeighbours : Component
    {
        public MeshFacetNeighbours() : base(new Nomen("Mesh Facet Neighbours", "Create a map from all mesh facets to all neighbouring facet indices.", "Molvon", "Geometry")) {}
        public MeshFacetNeighbours(IReader reader) : base(reader) {}
        protected override void AddInputs(InputAdder inputs)
        {
            inputs.AddMesh("Mesh", "Ms", "Mesh for facet map extraction.");
            inputs.AddEnum("Method", "Mt", "Topology used to find neighbouring facets.", NeighbourMethod.Edges);
        }
        protected override void AddOutputs(OutputAdder outputs) { outputs.AddInteger("Facets", "Fc", "For each facet, the list of neighbouring facet indices.", Access.Tree); }
        protected override void Process(IDataAccess access)
        {
            access.GetItem(0, out Mesh mesh);
            access.GetItem(1, out NeighbourMethod method);
            var neighbours = new Twig<int>[mesh.Faces.Count];
            for (int i = 0; i < neighbours.Length; i++)
            {
                access.Solution.Token.ThrowIfCancellationRequested();
                if (method == NeighbourMethod.Edges) neighbours[i] = Garden.TwigFromList(mesh.Faces.AdjacentFaces(i));
                else
                {
                    var indices = new SortedSet<int>();
                    foreach (int vertex in mesh.TopologyVertices.IndicesFromFace(i)) indices.UnionWith(mesh.TopologyVertices.ConnectedFaces(vertex));
                    indices.Remove(i);
                    neighbours[i] = Garden.TwigFromList(indices);
                }
            }
            access.SetTree(0, Garden.TreeFromTwigs(neighbours));
        }
        public enum NeighbourMethod
        {
            [UiName("Edges"), UiInfo("Facets sharing a topological edge.")] Edges,
            [UiName("Vertices"), UiInfo("Facets sharing a topological vertex.")] Vertices
        }
    }
}
