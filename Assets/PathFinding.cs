using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using Debug = UnityEngine.Debug;

public class PathFinding : MonoBehaviour
{
    public Grid grid;
    private Stopwatch stopwatch = new Stopwatch();

    private void Start()
    {
        if (grid == null) grid = GetComponent<Grid>();
    }

    public void FindPath(Vector3 startPos, Vector3 targetPos)
    {
        stopwatch.Restart();

        Node startNode = grid.NodeFromWorldPoint(startPos);
        Node targetNode = grid.NodeFromWorldPoint(targetPos);

        // Early exit if start or end is unwalkable
        if (!startNode.walkable || !targetNode.walkable)
        {
            Debug.LogWarning("Start or target node is not walkable!");
            stopwatch.Stop();
            return;
        }

        Heap<Node> openSet = new Heap<Node>(grid.GridMaxSize);
        HashSet<Node> closedSet = new HashSet<Node>();

        openSet.Add(startNode);

        while (openSet.Count > 0)
        {
            Node currentNode = openSet.RemoveFirst();
            closedSet.Add(currentNode);

            if (currentNode == targetNode)
            {
                stopwatch.Stop();
                Debug.Log($"Path found! Time: {stopwatch.ElapsedMilliseconds} ms, Nodes explored: {closedSet.Count}");
                RetracePath(startNode, targetNode);
                return;
            }

            foreach (Node neighbour in grid.GetNeighbours(currentNode))
            {
                if (!neighbour.walkable || closedSet.Contains(neighbour))
                    continue;

                int newCostToNeighbour = currentNode.gCost + GetDistance(currentNode, neighbour);

                if (newCostToNeighbour < neighbour.gCost || !openSet.Contains(neighbour))
                {
                    neighbour.gCost = newCostToNeighbour;
                    neighbour.hCost = GetDistance(neighbour, targetNode);
                    neighbour.parent = currentNode;

                    if (!openSet.Contains(neighbour))
                    {
                        openSet.Add(neighbour);
                    }
                    else
                    {
                        // Critical: Update priority in heap if better path found
                        openSet.UpdateItem(neighbour);
                    }
                }
            }
        }

        stopwatch.Stop();
        Debug.LogWarning($"No path found! Time: {stopwatch.ElapsedMilliseconds} ms");
        grid.path = new List<Node>(); // Clear path
    }

    void RetracePath(Node startNode, Node endNode)
    {
        List<Node> path = new List<Node>();
        Node currentNode = endNode;

        while (currentNode != startNode)
        {
            path.Add(currentNode);
            currentNode = currentNode.parent;
        }

        path.Reverse();
        grid.path = path;
    }

    int GetDistance(Node nodeA, Node other)
    {
        int dstX = Mathf.Abs(nodeA.xIndex - other.xIndex);
        int dstY = Mathf.Abs(nodeA.yIndex - other.yIndex);

        if (dstX > dstY)
            return 14 * dstY + 10 * (dstX - dstY);
        return 14 * dstX + 10 * (dstY - dstX);
    }
}