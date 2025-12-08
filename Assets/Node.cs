using UnityEngine;

public class Node : IHeapItem<Node>
{
    public bool walkable;
    public Vector3 worldPosition;
	public int xIndex;
	public int yIndex;
	public int gCost;
	public int hCost;
	public Node parent;

	public int fCost;  
//// g cost : distance from start node to current node ::: can be change over time
//// h cost : estimated distance from current node to goal : ::: can not be change over time
    public Node(bool b, Vector3 worldPoint, int x, int y)
    {
        walkable = b;
        worldPosition = worldPoint;
		xIndex = x;
		yIndex = y;
    }

    public int CompareTo(Node other)
    {
	    int compareValue = fCost.CompareTo(other.fCost);
	    if (compareValue == 0) compareValue = hCost.CompareTo(other.hCost);
	    return -compareValue;
    }

    public int HeapIndex { get; set; }
}
