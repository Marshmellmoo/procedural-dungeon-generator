using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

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

        public bool SharesPoint(Vector3 point)
        {

            return false;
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

public HashSet<Edge> EdgeList;
    public HashSet<Edge> ChosenEdges;
    public HashSet<Edge> RemainingEdges;

    // -- Privates --
    Random random;
    readonly float killChance = .01f;

    public DulaneyGraph()
    {
        random = new();
        ChosenEdges = new HashSet<Edge>();
        RemainingEdges = new HashSet<Edge>();
        EdgeList = new HashSet<Edge>();
    }

    // public void AddEdge(Tetrahedralization.Edge edge)
    // {
    //     Edge newEdge = new(edge);
    //     EdgeList.Add(newEdge);
    //     active = true;
    // }

    public List<DulaneyGraph.Edge> MinimumSpanningTree(List<Edge> edges, Vector3 start)
    {

        EdgeList = new HashSet<Edge>(edges);

        HashSet<Vector3> allVerticies = new();
        HashSet<Vector3> visitedVerticies = new();
        HashSet<Edge> unusedEdges = new();

        List<Edge> bestRoute = new();

        foreach (var edge in EdgeList)
        {
            allVerticies.Add(edge.PointA);
            allVerticies.Add(edge.PointB);
            unusedEdges.Add(edge);
        }

        visitedVerticies.Add(start);
        allVerticies.Remove(start);

        while (allVerticies.Count > 0)
        {

            float minimumCost = float.PositiveInfinity;
            Edge minimumCostEdge = null;

            foreach (var edge in unusedEdges)
            {
                if ((visitedVerticies.Contains(edge.PointA) && !visitedVerticies.Contains(edge.PointB)) ||
                (!visitedVerticies.Contains(edge.PointA) && visitedVerticies.Contains(edge.PointB)))
                {
                    if (edge.Distance < minimumCost)
                    {
                        minimumCostEdge = edge;
                        minimumCost = edge.Distance;
                    }

                }
            }

            if (minimumCostEdge != null)
            {

                Vector3 addedVertex = visitedVerticies.Contains(minimumCostEdge.PointA) ?
                                      minimumCostEdge.PointB : minimumCostEdge.PointA;

                bestRoute.Add(minimumCostEdge);
                unusedEdges.Remove(minimumCostEdge);                
                visitedVerticies.Add(addedVertex);
                allVerticies.Remove(addedVertex);

            }
        }

        RemainingEdges = unusedEdges;
        ChosenEdges = new HashSet<Edge>(bestRoute);
        return bestRoute;
    }

    public void IncludeRandomEdges() {

        List<Edge> remainingEdges = new List<Edge>(RemainingEdges);
        foreach (var edge in remainingEdges)
        {
            if (random.NextDouble() < killChance)
            {
                ChosenEdges.Add(edge);
                RemainingEdges.Remove(edge);
            }
        }
    }
}