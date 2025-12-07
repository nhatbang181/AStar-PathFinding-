using System;
using System.Collections.Generic;
using UnityEngine;

public class PathFinding : MonoBehaviour
{
    public Grid grid;

    private void Start()
    {
        if (grid == null) grid = GetComponent<Grid>();
    }

    //// Generate the shortest path between two node using A star algorithm
    public List<Node> GenerateShortestPathAStar(Vector3 startPosition, Vector3 endPosition)
    {
        Node startNode = grid.NodeFromWorldPoint(startPosition);
        Node endNode = grid.NodeFromWorldPoint(endPosition);
     List<Node> openList = new List<Node>();
     List<Node> closedList = new List<Node>();
     openList.Add(startNode);

     while (openList.Count > 0)
     {
         //!< Find the node in the open list with the lowest f score.
         Node currentNode = openList[0];
         for (int i = 1; i < openList.Count; i++)
         {
             if (openList[i].fCost < currentNode.fCost   ||( openList[i].fCost == currentNode.fCost  && openList[i].hCost < currentNode.hCost)) 
                 currentNode = openList[i];
         }
         openList.Remove(currentNode);
         closedList.Add(currentNode);
         if (currentNode == endNode)
         {
             return RetracePath(startNode, endNode);
         }
         foreach (Node neighbour in grid.GetNeighbours(currentNode))
         {
             if (!neighbour.walkable || closedList.Contains(neighbour)) continue;
             int newMovementCostToNeighbour = currentNode.gCost + CalculateDistance(currentNode, neighbour);
             if (newMovementCostToNeighbour < neighbour.gCost || !openList.Contains(neighbour))
             {
                 neighbour.gCost = newMovementCostToNeighbour;
                 neighbour.hCost = CalculateDistance(neighbour, endNode);
                 neighbour.fCost = neighbour.gCost + neighbour.hCost;
                 neighbour.parent = currentNode;
                 if (!openList.Contains(neighbour)) openList.Add(neighbour);
             }
         }
     }
     return RetracePath(startNode, endNode);
    }

    List<Node> RetracePath(Node startNode, Node endNode)
    {
        List <Node> path = new List<Node>();
        Node currentNode = endNode;
        while (currentNode != startNode)
        {
            path.Add(currentNode);
            currentNode = currentNode.parent;
        }
        path.Reverse();
        return path;
    }
    public int CalculateDistance(Node nodeA, Node nodeB)
    {
        
        int distanceHorizontal = Mathf.Abs(nodeA.xIndex - nodeB.xIndex) ;
        int distanceVertical = Mathf.Abs(nodeA.yIndex - nodeB.yIndex);
        if (distanceHorizontal > distanceVertical) return 14 * distanceVertical + 10 * (distanceHorizontal - distanceVertical);;
        return 14 * distanceHorizontal + 10 * (distanceVertical - distanceHorizontal);
    }
    
    
}
