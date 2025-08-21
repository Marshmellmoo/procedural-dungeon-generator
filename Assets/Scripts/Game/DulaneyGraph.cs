using System.Collections.Generic;
using UnityEngine;

public class DulaneyGraph
{
    public class Edge
    {
        public Vector3 PointA;
        public Vector3 PointB;
        public float Distance;
        public Edge(Tetrahedralization.Edge edge)
        {
            PointA = edge.pointA;
            PointB = edge.pointB;
            Distance = Vector3.Distance(PointA, PointB);
        }

        override public bool Equals(object obj)
        {
            if (obj is Edge other)
            {
                return (PointA == other.PointA && PointB == other.PointB) ||
                       (PointA == other.PointB && PointB == other.PointA);
            }
            return false;
        }

        override public int GetHashCode()
        {
            return PointA.GetHashCode() ^ PointB.GetHashCode();
        }
    }

    public HashSet<Edge> edgeList;
    public HashSet<Edge> chosenEdges;

    public DulaneyGraph()
    {
        edgeList = new HashSet<Edge>();
        chosenEdges = new HashSet<Edge>();
    }

    public void AddEdge(Tetrahedralization.Edge edge)
    {
        Edge newEdge = new(edge);
        edgeList.Add(newEdge);
    }

    void MinimumSpanningTree()
    { 
        
    }





    // class Node(string name, Vector3 position)
    // {
    //     public String current = name;
    //     public Vector3 position = position;
    //     public List<Node> neighbors = new();

    //     Node FindClosestNeighbor()
    //     {
    //         if (neighbors.Count = 0) { return null; }
    //         Node closest = neighbors.Max(n => n.position.Distance(this.position));
    //     }

    // }

    // public string name;
    // public Dictionary<string, Node> nodes;

    // public DulaneyGraph(string name)
    // {
    //     name = name;
    //     nodes = new Dictionary<string, Node>();
    // }

    // void AddNode(string name, Vector3 position)
    // {
    //     Node newNode = new(position);
    //     nodes.Add(name, newNode);
    // }

    // Node GetNode(string node)
    // {
    //     return nodes[node];
    // }

    // void ConnectNodes(string a, string b)
    // {
    //     if (!a.neighbors.contains(GetNode(b))) { a.neighbors.Add(b); }
    //     if (!b.neighbors.contains(GetNode(a))) { b.neighbors.Add(a); }
    // }

    // List<Node> GetNeighbors(string node)
    // {
    //     return node.neighbors;
    // }

    // Node GetClosestNeighbor(string node)
    // {
    //     return node.FindClosestNeighbor();
    // }

    // List<Node> GetAllNodes()
    // {
    //     return nodes;
    // }
}