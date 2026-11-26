using System.Collections.Generic;
using UnityEngine;

public class BlockGrid : MonoBehaviour
{
    public GameObject block;
    public float spacing = 1.5f;
    public List<GameObject> blocks = new List<GameObject>();
    private List<Vector2> allGridSlots = new List<Vector2>();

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
        allGridSlots.Clear();

        int columns = 6;
        int rows = 3;
        int totalBlocks = columns * rows;
        int index = 0;

        for (int x = 0; x < columns; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                Vector2 slotPos = new Vector2(x * spacing, y * spacing);
                allGridSlots.Add(slotPos);

                GameObject obj = Instantiate(block, Vector2.zero, Quaternion.identity, transform);
                obj.transform.localPosition = slotPos;

                SpriteRenderer sr = obj.GetComponentInChildren<SpriteRenderer>();
                if (sr != null)
                {
                    float hue = (float)index / totalBlocks;
                    sr.color = Color.HSVToRGB(hue, 0.8f, 0.95f);
                }

                blocks.Add(obj);
                index++;
            }
        }
    }

    public void SwapBlockLocations(GameObject blockBeingDestroyed = null)
    {
        List<GameObject> activeBlocks = new List<GameObject>();

        foreach (GameObject b in blocks)
        {
            if (b != null && b != blockBeingDestroyed)
            {
                activeBlocks.Add(b);
            }
        }

        if (activeBlocks.Count <= 1 || allGridSlots.Count < activeBlocks.Count)
        {
            return;
        }

        // Copy all 18 grid slots (both occupied and empty) and shuffle them
        List<Vector2> availableSlots = new List<Vector2>(allGridSlots);
        for (int i = availableSlots.Count - 1; i > 0; i--)
        {
            int randIndex = Random.Range(0, i + 1);
            Vector2 temp = availableSlots[i];
            availableSlots[i] = availableSlots[randIndex];
            availableSlots[randIndex] = temp;
        }

        for (int i = 0; i < activeBlocks.Count; i++)
        {
            activeBlocks[i].transform.localPosition = availableSlots[i];
        }

        Physics2D.SyncTransforms();
    }

    public int ActiveBlockCount()
    {
        int count = 0;
        foreach (GameObject b in blocks)
        {
            if (b != null)
            {
                count++;
            }
        }
        return count;
    }
}