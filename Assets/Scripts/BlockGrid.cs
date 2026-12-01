using System.Collections.Generic;
using UnityEngine;

public class BlockGrid : MonoBehaviour
{
    public GameObject block;
    public float spacing;
    public int columns = 6;
    public int rows = 3;

    public List<GameObject> blocks = new List<GameObject>();

    void Start()
    {
        CreateGrid();
    }

    public void CreateGrid()
    {
        foreach (GameObject b in blocks)
        {
            if (b != null)
            {
                Destroy(b);
            }
        }
        blocks.Clear();

        // Spawn a single block in a random starting grid cell
        SpawnBlockAtRandomFreeSlot();
    }

    public void SpawnBlockAtRandomFreeSlot()
    {
        List<Vector2Int> freeSlots = new List<Vector2Int>();

        for (int x = 0; x < columns; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                Vector2 targetLocalPos = new Vector2(x * spacing, y * spacing);
                if (!IsSlotOccupied(targetLocalPos))
                {
                    freeSlots.Add(new Vector2Int(x, y));
                }
            }
        }

        // Grid is full — do nothing
        if (freeSlots.Count == 0)
        {
            return;
        }

        Vector2Int chosenSlot = freeSlots[Random.Range(0, freeSlots.Count)];
        GameObject obj = Instantiate(block, Vector2.zero, Quaternion.identity, transform);
        obj.transform.localPosition = new Vector2(chosenSlot.x * spacing, chosenSlot.y * spacing);
        blocks.Add(obj);
    }

    private bool IsSlotOccupied(Vector2 targetLocalPos)
    {
        blocks.RemoveAll(b => b == null);

        foreach (GameObject b in blocks)
        {
            if (b == null) continue;
            if (!b.activeInHierarchy) continue;

            if (Vector2.Distance(b.transform.localPosition, targetLocalPos) < 0.01f)
            {
                return true;
            }
        }

        return false;
    }

    public int ActiveBlockCount()
    {
        int count = 0;
        foreach (GameObject b in blocks)
        {
            if (b != null && b.activeInHierarchy)
            {
                count++;
            }
        }
        return count;
    }
}