using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Tetrahedralization
{
    public class Edge
    {
        public Vector3 pointA;
        public Vector3 pointB;
        public bool bad;

        public Edge(Vector3 pointA, Vector3 pointB)
        {
            this.pointA = pointA;
            this.pointB = pointB;
        }

        public override bool Equals(object obj)
        {
            if (obj is Edge other)
            {
                return (pointA == other.pointA && pointB == other.pointB) ||
                       (pointA == other.pointB && pointB == other.pointA);
            }
            return false;
        }

        public override int GetHashCode()
        {
            int hashA = pointA.GetHashCode();
            int hashB = pointB.GetHashCode();
            int[] hashes = new int[] { hashA, hashB };
            Array.Sort(hashes);
            int hash = 17;
            hash = hash * 31 + hashes[0];
            hash = hash * 31 + hashes[1];
            return hash;
        }
    }

    public class Triangle
    {
        public Vector3 pointA;
        public Vector3 pointB;
        public Vector3 pointC;
        public bool bad;
        public HashSet<Edge> edges = new HashSet<Edge>();

        public Triangle(Vector3 pointA, Vector3 pointB, Vector3 pointC)
        {
            this.pointA = pointA;
            this.pointB = pointB;
            this.pointC = pointC;
            InitializeEdges();
        }

        public Triangle(Edge edge, Vector3 newPoint)
        {
            pointA = edge.pointA;
            pointB = edge.pointB;
            pointC = newPoint;
            InitializeEdges();
        }

        private void InitializeEdges()
        {
            edges.Add(new Edge(pointA, pointB));
            edges.Add(new Edge(pointB, pointC));
            edges.Add(new Edge(pointC, pointA));
        }

        public override bool Equals(object obj)
        {
            if (obj is Triangle other)
            {
                // Check all possible permutations of vertices
                HashSet<Vector3> thisVerts = new HashSet<Vector3> { pointA, pointB, pointC };
                HashSet<Vector3> otherVerts = new HashSet<Vector3> { other.pointA, other.pointB, other.pointC };
                return thisVerts.SetEquals(otherVerts);
            }
            return false;
        }

        public override int GetHashCode()
        {
            int hashA = pointA.GetHashCode();
            int hashB = pointB.GetHashCode();
            int hashC = pointC.GetHashCode();
            int[] hashes = new int[] { hashA, hashB, hashC };
            Array.Sort(hashes);
            int hash = 17;
            hash = hash * 31 + hashes[0];
            hash = hash * 31 + hashes[1];
            hash = hash * 31 + hashes[2];
            return hash;
        }

        // Check if triangle shares vertices with super tetrahedron
        public bool HasSuperVertex(Tetrahedron superTetra)
        {
            return pointA == superTetra.pointA || pointA == superTetra.pointB || pointA == superTetra.pointC || pointA == superTetra.pointD ||
                   pointB == superTetra.pointA || pointB == superTetra.pointB || pointB == superTetra.pointC || pointB == superTetra.pointD ||
                   pointC == superTetra.pointA || pointC == superTetra.pointB || pointC == superTetra.pointC || pointC == superTetra.pointD;
        }
    }

    public class Tetrahedron
    {
        public Vector3 pointA;
        public Vector3 pointB;
        public Vector3 pointC;
        public Vector3 pointD;
        public bool bad;

        public HashSet<Triangle> faces { get; set; }

        public Vector3 circumcenter;
        public float circumradius;

        public Tetrahedron(Vector3 pointA, Vector3 pointB, Vector3 pointC, Vector3 pointD)
        {
            this.pointA = pointA;
            this.pointB = pointB;
            this.pointC = pointC;
            this.pointD = pointD;
            faces = new();

            CreateCircumsphere();
            InitializeFaces();
        }

        public Tetrahedron(Triangle triangle, Vector3 newPoint)
        {
            pointA = triangle.pointA;
            pointB = triangle.pointB;
            pointC = triangle.pointC;
            pointD = newPoint;
            faces = new();

            CreateCircumsphere();
            InitializeFaces();
        }

        void CreateCircumsphere()
        {
            // Use the determinant formula for 3D circumsphere
            float a = CalculateDeterminant(
                pointA.x, pointA.y, pointA.z, 1,
                pointB.x, pointB.y, pointB.z, 1,
                pointC.x, pointC.y, pointC.z, 1,
                pointD.x, pointD.y, pointD.z, 1
            );

            if (Mathf.Abs(a) < 1e-10f)
            {
                // Degenerate case - points are coplanar
                circumcenter = (pointA + pointB + pointC + pointD) * 0.25f;
                circumradius = float.MaxValue;
                return;
            }

            float pointASquared = pointA.sqrMagnitude;
            float pointBSquared = pointB.sqrMagnitude;
            float pointCSquared = pointC.sqrMagnitude;
            float pointDSquared = pointD.sqrMagnitude;

            float Dx = CalculateDeterminant(
                pointASquared, pointA.y, pointA.z, 1,
                pointBSquared, pointB.y, pointB.z, 1,
                pointCSquared, pointC.y, pointC.z, 1,
                pointDSquared, pointD.y, pointD.z, 1
            );

            float Dy = -CalculateDeterminant(
                pointASquared, pointA.x, pointA.z, 1,
                pointBSquared, pointB.x, pointB.z, 1,
                pointCSquared, pointC.x, pointC.z, 1,
                pointDSquared, pointD.x, pointD.z, 1
            );

            float Dz = CalculateDeterminant(
                pointASquared, pointA.x, pointA.y, 1,
                pointBSquared, pointB.x, pointB.y, 1,
                pointCSquared, pointC.x, pointC.y, 1,
                pointDSquared, pointD.x, pointD.y, 1
            );

            circumcenter = new Vector3(
                Dx / (2 * a),
                Dy / (2 * a),
                Dz / (2 * a)
            );

            circumradius = Vector3.Distance(circumcenter, pointA);
        }

        // Helper method to calculate 4x4 determinant
        float CalculateDeterminant(float a11, float a12, float a13, float a14,
                                  float a21, float a22, float a23, float a24,
                                  float a31, float a32, float a33, float a34,
                                  float a41, float a42, float a43, float a44)
        {
            return a11 * (a22 * (a33 * a44 - a34 * a43) - a23 * (a32 * a44 - a34 * a42) + a24 * (a32 * a43 - a33 * a42)) -
                   a12 * (a21 * (a33 * a44 - a34 * a43) - a23 * (a31 * a44 - a34 * a41) + a24 * (a31 * a43 - a33 * a41)) +
                   a13 * (a21 * (a32 * a44 - a34 * a42) - a22 * (a31 * a44 - a34 * a41) + a24 * (a31 * a42 - a32 * a41)) -
                   a14 * (a21 * (a32 * a43 - a33 * a42) - a22 * (a31 * a43 - a33 * a41) + a23 * (a31 * a42 - a32 * a41));
        }

        void InitializeFaces()
        {
            faces.Add(new Triangle(pointA, pointB, pointC));
            faces.Add(new Triangle(pointA, pointB, pointD));
            faces.Add(new Triangle(pointA, pointC, pointD));
            faces.Add(new Triangle(pointB, pointC, pointD));
        }

        public bool PointInCircumsphere(Vector3 point)
        {
            float dist = Vector3.Distance(point, circumcenter);
            return dist < circumradius - 1e-6f; // Add small epsilon for numerical stability
        }

        public bool HasSuperVertex(Tetrahedron superTetra)
        {
            return pointA == superTetra.pointA || pointA == superTetra.pointB || pointA == superTetra.pointC || pointA == superTetra.pointD ||
                   pointB == superTetra.pointA || pointB == superTetra.pointB || pointB == superTetra.pointC || pointB == superTetra.pointD ||
                   pointC == superTetra.pointA || pointC == superTetra.pointB || pointC == superTetra.pointC || pointC == superTetra.pointD ||
                   pointD == superTetra.pointA || pointD == superTetra.pointB || pointD == superTetra.pointC || pointD == superTetra.pointD;
        }

        public override bool Equals(object obj)
        {
            if (obj is Tetrahedron other)
            {
                HashSet<Vector3> thisVerts = new HashSet<Vector3> { pointA, pointB, pointC, pointD };
                HashSet<Vector3> otherVerts = new HashSet<Vector3> { other.pointA, other.pointB, other.pointC, other.pointD };
                return thisVerts.SetEquals(otherVerts);
            }
            return false;
        }

        public override int GetHashCode()
        {
            int hashA = pointA.GetHashCode();
            int hashB = pointB.GetHashCode();
            int hashC = pointC.GetHashCode();
            int hashD = pointD.GetHashCode();
            int[] hashes = new int[] { hashA, hashB, hashC, hashD };
            Array.Sort(hashes);
            int hash = 17;
            hash = hash * 31 + hashes[0];
            hash = hash * 31 + hashes[1];
            hash = hash * 31 + hashes[2];
            hash = hash * 31 + hashes[3];
            return hash;
        }
    }

    public List<Vector3> Points { get; private set; }
    public List<Edge> Edges { get; private set; }
    public List<Triangle> Triangles { get; private set; }
    public List<Tetrahedron> Tetrahedrons { get; private set; }

    public Tetrahedralization()
    {
        Points = new List<Vector3>();
        Edges = new List<Edge>();
        Triangles = new List<Triangle>();
        Tetrahedrons = new List<Tetrahedron>();
    }

    public Tetrahedralization Triangulate(List<Vector3> points)
    {
        Tetrahedralization tetrahedralization = new Tetrahedralization();
        tetrahedralization.Points = points;
        Points = points;

        // Creating super tetrahedron
        Tetrahedron superTetra = CreateSuperTetrahedron();
        HashSet<Tetrahedron> tetrahedra = new HashSet<Tetrahedron> { superTetra };

        foreach (var point in points)
        {
            HashSet<Triangle> cavity = new HashSet<Triangle>();

            // Find all tetrahedra whose circumsphere contains the point
            var badTetrahedra = tetrahedra.Where(tetra => tetra.PointInCircumsphere(point)).ToList();

            // Collect all faces of bad tetrahedra
            foreach (var badTetra in badTetrahedra)
            {
                foreach (var face in badTetra.faces)
                {
                    cavity.Add(face);
                }
                tetrahedra.Remove(badTetra);
            }

            // Find boundary faces (faces that appear only once in the cavity)
            var boundaryFaces = new HashSet<Triangle>();
            foreach (var face in cavity)
            {
                int count = cavity.Count(f => f.Equals(face));
                if (count == 1)
                {
                    boundaryFaces.Add(face);
                }
            }

            // Create new tetrahedra by connecting boundary faces to the new point
            foreach (var boundaryFace in boundaryFaces)
            {
                var newTetrahedron = new Tetrahedron(boundaryFace, point);
                tetrahedra.Add(newTetrahedron);
            }
        }

        // Remove tetrahedra that share vertices with super tetrahedron
        var finalTetrahedra = tetrahedra.Where(tetra => !tetra.HasSuperVertex(superTetra)).ToList();

        // Collect all triangles and edges from final tetrahedra
        var finalTriangles = new HashSet<Triangle>();
        var finalEdges = new HashSet<Edge>();

        foreach (var tetra in finalTetrahedra)
        {
            foreach (var face in tetra.faces)
            {
                if (!face.HasSuperVertex(superTetra))
                {
                    finalTriangles.Add(face);
                    foreach (var edge in face.edges)
                    {
                        finalEdges.Add(edge);
                    }
                }
            }
        }

        Edges = finalEdges.ToList();
        Triangles = finalTriangles.ToList();
        Tetrahedrons = finalTetrahedra;

        tetrahedralization.Edges = new List<Edge>(finalEdges);
        tetrahedralization.Triangles = new List<Triangle>(finalTriangles);
        tetrahedralization.Tetrahedrons = finalTetrahedra;

        return tetrahedralization;
    }

    Tetrahedron CreateSuperTetrahedron()
    {
        if (Points.Count == 0)
        {
            // Default super tetrahedron if no points
            return new Tetrahedron(
                new Vector3(-1000, -1000, -1000),
                new Vector3(1000, -1000, -1000),
                new Vector3(0, 1000, -1000),
                new Vector3(0, 0, 1000)
            );
        }

        float minX = Points.Min(p => p.x);
        float minY = Points.Min(p => p.y);
        float minZ = Points.Min(p => p.z);
        float maxX = Points.Max(p => p.x);
        float maxY = Points.Max(p => p.y);
        float maxZ = Points.Max(p => p.z);

        float span = Mathf.Max(maxX - minX, maxY - minY, maxZ - minZ);
        float midX = (maxX + minX) / 2;
        float midY = (maxY + minY) / 2;
        float midZ = (maxZ + minZ) / 2;

        float radius = span * 10; // Increased scale factor

        // Create a large tetrahedron that encompasses all points
        Vector3 vertexA = new Vector3(midX - radius, midY - radius, midZ - radius);
        Vector3 vertexB = new Vector3(midX + radius, midY - radius, midZ - radius);
        Vector3 vertexC = new Vector3(midX, midY + radius, midZ - radius);
        Vector3 vertexD = new Vector3(midX, midY, midZ + radius);

        return new Tetrahedron(vertexA, vertexB, vertexC, vertexD);
    }
    

}