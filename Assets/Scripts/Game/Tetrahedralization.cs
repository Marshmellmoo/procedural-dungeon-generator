using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TextCore;
public class Tetrahedralization : MonoBehaviour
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
            // Use unordered hash code for triangle vertices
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
                return (pointA == other.pointA && pointB == other.pointB && pointC == other.pointC) ||
                       (pointA == other.pointB && pointB == other.pointC && pointC == other.pointA) ||
                       (pointA == other.pointC && pointB == other.pointA && pointC == other.pointB);
            }
            return false;
        }

        public override int GetHashCode()
        {
            // Use unordered hash code for triangle vertices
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
            float a = new Matrix4x4(
                new Vector4(pointA.x, pointB.x, pointC.x, pointD.x),
                new Vector4(pointA.y, pointB.y, pointC.y, pointD.y),
                new Vector4(pointA.z, pointB.z, pointC.z, pointD.z),
                new Vector4(1, 1, 1, 1)
            ).determinant;

            float pointASquared = pointA.sqrMagnitude;
            float pointBSquared = pointB.sqrMagnitude;
            float pointCSquared = pointC.sqrMagnitude;
            float pointDSquared = pointD.sqrMagnitude;

            float Dx = new Matrix4x4(
                new Vector4(pointASquared, pointBSquared, pointCSquared, pointDSquared),
                new Vector4(pointA.y, pointB.y, pointC.y, pointD.y),
                new Vector4(pointA.z, pointB.z, pointC.z, pointD.z),
                new Vector4(1, 1, 1, 1)
            ).determinant;

            float Dy = new Matrix4x4(
                new Vector4(pointASquared, pointBSquared, pointCSquared, pointDSquared),
                new Vector4(pointA.x, pointB.x, pointC.x, pointD.x),
                new Vector4(pointA.z, pointB.z, pointC.z, pointD.z),
                new Vector4(1, 1, 1, 1)
            ).determinant;

            float Dz = new Matrix4x4(
                new Vector4(pointASquared, pointBSquared, pointCSquared, pointDSquared),
                new Vector4(pointA.x, pointB.x, pointC.x, pointD.x),
                new Vector4(pointA.y, pointB.y, pointC.y, pointD.y),
                new Vector4(1, 1, 1, 1)
            ).determinant;

            float c = new Matrix4x4(
                new Vector4(pointASquared, pointBSquared, pointCSquared, pointDSquared),
                new Vector4(pointA.x, pointB.x, pointC.x, pointD.x),
                new Vector4(pointA.y, pointB.y, pointC.y, pointD.y),
                new Vector4(pointA.z, pointB.z, pointC.z, pointD.z)
            ).determinant;

            circumcenter = new Vector3(
                Dx / (2 * a),
                Dy / (2 * a),
                Dz / (2 * a)
            );

            circumradius = (float)(Math.Sqrt((Dx * Dx) + (Dy * Dy) + (Dz * Dz) - (4 * a * c)) / (2 * a));

        }

        void InitializeFaces()
        {
            faces.Add(new Triangle(pointA, pointB, pointC));
            faces.Add(new Triangle(pointA, pointB, pointD));
            faces.Add(new Triangle(pointB, pointC, pointD));
            faces.Add(new Triangle(pointC, pointD, pointA));
        }

        public bool PointInCircumsphere(Vector3 point)
        {
            float distSq = (point - circumcenter).sqrMagnitude;
            float radiusSq = circumradius * circumradius;
            return distSq < radiusSq;
        }

        public bool HasMatchingVertex(Tetrahedron otherTetra)
        {
            return pointA == otherTetra.pointA || pointB == otherTetra.pointB || pointC == otherTetra.pointC || pointD == otherTetra.pointD ||
            pointA == otherTetra.pointB || pointB == otherTetra.pointC || pointC == otherTetra.pointD || pointD == otherTetra.pointA ||
            pointA == otherTetra.pointC || pointB == otherTetra.pointD || pointC == otherTetra.pointA || pointD == otherTetra.pointB ||
            pointA == otherTetra.pointD || pointB == otherTetra.pointA || pointC == otherTetra.pointB || pointD == otherTetra.pointC;
        }

        public override bool Equals(object obj)
        {
            if (obj is Tetrahedron other)
            {
                return (pointA == other.pointA && pointB == other.pointB && pointC == other.pointC && pointD == other.pointD) ||
                       (pointA == other.pointB && pointB == other.pointC && pointC == other.pointD && pointD == other.pointA) ||
                       (pointA == other.pointC && pointB == other.pointD && pointC == other.pointA && pointD == other.pointB) ||
                       (pointA == other.pointD && pointB == other.pointA && pointC == other.pointB && pointD == other.pointC);
            }
            return false;
        }

        public override int GetHashCode()
        {
            // Use unordered hash code for tetrahedron vertices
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

    // Needs to return a graph of already connected edges, etc.
    public Tetrahedralization Triangulate(List<Vector3> points)
    {
        Tetrahedralization tetrahedralization = new Tetrahedralization();
        tetrahedralization.Points = points;

        // Creating super tetrahedron / triangle.
        Tetrahedron superTetra = CreateSuperTetrahedron();

        HashSet<Edge> edges = new();
        HashSet<Triangle> triangles = new();
        HashSet<Tetrahedron> tetrahedra = new() { superTetra };

        foreach (var point in points)
        {

            HashSet<Edge> boundaryEdges = new();
            HashSet<Triangle> boundaryFaces = new();

            // Checking every tetrahedron for points that may overlap it's circumsphere. 
            foreach (var tetra in tetrahedra)
            {
                if (tetra.PointInCircumsphere(point))
                {
                    tetra.bad = true;
                    foreach (var face in tetra.faces)
                    {
                        face.bad = true;
                        boundaryFaces.Add(face);
                        foreach (var edge in face.edges)
                        { edge.bad = true; boundaryEdges.Add(edge); }
                    }
                }
            }

            // Remove bad tetrahedron, triangles, and edges.
            edges.RemoveWhere(edge => edge.bad);
            triangles.RemoveWhere(triangle => triangle.bad);
            tetrahedra.RemoveWhere(tetra => tetra.bad);

            // Fill in all the cavities!
            foreach (var edge in boundaryEdges)
            {
                Triangle newTriangle = new(edge, point);
                triangles.Add(newTriangle);
                edges.Add(edge);
            }

            foreach (var face in boundaryFaces)
            {
                Tetrahedron newTetrahedron = new(face, point);
                tetrahedra.Add(newTetrahedron);
            }

        }

        // Getting rid of supertetrahedron.
        List<Tetrahedron> toRemove = new List<Tetrahedron>();

        foreach (var tetra in tetrahedra) { if (tetra.HasMatchingVertex(superTetra)) { toRemove.Add(tetra); } }
        foreach (var tetra in toRemove) { tetrahedra.Remove(tetra); }

        tetrahedralization.Edges = new List<Edge>(edges);
        tetrahedralization.Triangles = new List<Triangle>(triangles);
        tetrahedralization.Tetrahedrons = new List<Tetrahedron>(tetrahedra);
        
        return tetrahedralization;

    }

    Tetrahedron CreateSuperTetrahedron()
    {
        int scaleFactor = 3;

        List<float> xCoordinates = new List<float>();
        List<float> yCoordinates = new List<float>();
        List<float> zCoordinates = new List<float>();

        foreach (Vector3 point in Points)
        {
            xCoordinates.Add(point.x);
            yCoordinates.Add(point.y);
            zCoordinates.Add(point.z);
        }

        float minX = Mathf.Min(xCoordinates.ToArray());
        float minY = Mathf.Min(yCoordinates.ToArray());
        float minZ = Mathf.Min(zCoordinates.ToArray());

        float maxX = Mathf.Max(xCoordinates.ToArray());
        float maxY = Mathf.Max(yCoordinates.ToArray());
        float maxZ = Mathf.Max(zCoordinates.ToArray());

        float span = Mathf.Max(maxX - minX, maxY - minY, maxZ - minZ);

        float midX = (maxX + minX) / 2;
        float midY = (maxY + minY) / 2;
        float midZ = (maxZ + minZ) / 2;

        float radius = span * scaleFactor;

        Vector3 vertexA = new Vector3(midX - (3 * radius), midY - radius, midZ - radius);
        Vector3 vertexB = new Vector3(midX + (3 * radius), midY - radius, midZ - radius);
        Vector3 vertexC = new Vector3(midX, midY + (3 * radius), midZ - radius);
        Vector3 vertexD = new Vector3(midX, midY, midZ + (3 * radius));

        return new Tetrahedron(vertexA, vertexB, vertexC, vertexD);
        
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
