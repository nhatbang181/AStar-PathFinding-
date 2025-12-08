using System;
using System.Collections.Generic;
using System.Xml.XPath;
using UnityEngine;

public class Grid : MonoBehaviour
{
   public Vector2 worldSize;
   public Transform player;
   public Node[,] grid ;
   private int gridSizeX, gridSizeY;
   public float nodeRadius;
   private Vector3 worldBottomLeft;
   private float nodeDiameter;
   public LayerMask unwalkableMask;   
   private PathFinding pathFinding;
   public Transform target;
   public List<Node> path = new List<Node>();
   public int GridMaxSize { get => gridSizeX * gridSizeY;}
   private void Start()
   {
      transform.position = new Vector3(0, 0, 0);
      nodeDiameter = nodeRadius * 2;
      gridSizeX = Mathf.RoundToInt(worldSize.x / nodeDiameter);
      gridSizeY = Mathf.RoundToInt(worldSize.y / nodeDiameter);
      worldBottomLeft = transform.position - Vector3.right *  (worldSize.x / 2)  - Vector3.forward * (worldSize.y / 2);
      CreateGrid();
      pathFinding = GetComponent<PathFinding>();
   }

   private void Update()
   {
      if (Input.GetKeyDown(KeyCode.Space)) 
      pathFinding.FindPath(player.position, target.position);
   }

   private void CreateGrid(){
      grid = new Node[gridSizeX, gridSizeY];
      for (int x = 0 ; x < gridSizeX ; x++)
      {
         for (int y = 0 ; y < gridSizeY ; y++)
         {
            Vector3 worldPoint = worldBottomLeft + Vector3.right * (x * nodeDiameter + nodeRadius) + Vector3.forward * (y * nodeDiameter + nodeRadius);
            bool walkable = !(Physics.CheckSphere(worldPoint, nodeRadius, unwalkableMask));
            grid[x, y] = new Node(walkable, worldPoint,x,y);
         }
      }
   }

   public Node NodeFromWorldPoint(Vector3 worldPosition)
   {
    float percentX = (worldPosition.x + worldSize.x / 2) / worldSize.x;
     float percentY = (worldPosition.z + worldSize.y / 2) / worldSize.y;
     percentX = Mathf.Clamp01(percentX);
     percentY = Mathf.Clamp01(percentY);
     int x = Mathf.RoundToInt((gridSizeX - 1) * percentX);
     int y = Mathf.RoundToInt((gridSizeY - 1) * percentY);
      return grid[x, y];
   }
   public List<Node> GetNeighbours(Node node) {
      List <Node> neighbours = new List<Node>();
      int targetNodeXIndex = node.xIndex;
      int targetNodeYIndex = node.yIndex;
      for (int x = -1; x <= 1; x++)
      {
         for (int y = -1; y <= 1; y++)
         {
            if (x == 0 && y == 0) continue;
            int checkX = targetNodeXIndex + x;
            int checkY = targetNodeYIndex + y;
            if (checkX >= 0 && checkX < gridSizeX && checkY >= 0 && checkY < gridSizeY)
            {
               neighbours.Add(grid[checkX, checkY]);
            }
         }
      }
      return neighbours;
   }
   private void OnDrawGizmos()
   {
      Gizmos.color = Color.blue;
      Vector3 wordCubeDrawSize = new Vector3(worldSize.x, 1, worldSize.y);
      Gizmos.DrawWireCube(transform.position, wordCubeDrawSize);
      if (grid != null)
      {
    
         for (int x = 0 ; x < gridSizeX ; x++)
         {
            for (int y = 0 ; y < gridSizeY ; y++)
            {
               if (grid[x, y] == null) continue;
               if (!grid[x, y].walkable)
               {
                  Gizmos.color = Color.red;
               }
               else
               {
                  Gizmos.color = Color.green;
               }
               Vector3 worldPoint = worldBottomLeft + Vector3.right * (x * nodeDiameter + nodeRadius) + Vector3.forward * (y * nodeDiameter + nodeRadius);
               Gizmos.DrawCube(worldPoint, Vector3.one * ((nodeRadius - 0.1f) * 2));
            }
         }   
         Node playerNode = NodeFromWorldPoint(player.position);
         Gizmos.color = Color.yellow;
         Gizmos.DrawCube(playerNode.worldPosition, Vector3.one * ((nodeRadius - 0.1f) * 2));
         List <Node> neighbours = GetNeighbours(playerNode);
         Gizmos.color = Color.cyan;
         foreach (Node neighbour in neighbours)
         {
            Gizmos.DrawCube(neighbour.worldPosition, Vector3.one * ((nodeRadius - 0.1f) * 2));
         }
      }

    
      if (path.Count > 0)
      {
      Gizmos.color = Color.magenta;;
      for (int i = 0; i < path.Count; i++)
      {
         Gizmos.DrawCube(path[i].worldPosition, Vector3.one * ((nodeRadius - 0.1f) * 2));
      }
      }
   }
  
}
