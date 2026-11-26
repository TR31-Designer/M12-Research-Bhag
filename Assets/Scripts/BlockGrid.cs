using System.Collections.Generic;
using UnityEngine;

public class BlockGrid : MonoBehaviour
{
    public GameObject block;
    public float spacing;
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

        int columns = 6;
        int rows = 3;
        int totalBlocks = columns * rows;
        int index = 0;

        for (int x = 0; x < columns; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                GameObject obj = Instantiate(block, Vector2.zero, Quaternion.identity, transform);
                obj.transform.localPosition = new Vector2(x * spacing, y * spacing);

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
        List<Vector2> positions = new List<Vector2>();

        foreach (GameObject b in blocks)
        {
            if (b != null && b != blockBeingDestroyed)
            {
                activeBlocks.Add(b);
                positions.Add(b.transform.localPosition);
            }
        }

        if (activeBlocks.Count <= 1)
        {
            return;
        }

        // Shift positions by a random offset (1 to count - 1) so every block changes spot
        int shift = Random.Range(1, activeBlocks.Count);

        for (int i = 0; i < activeBlocks.Count; i++)
        {
            Vector2 targetLocalPos = positions[(i + shift) % activeBlocks.Count];
            GameObject currentBlock = activeBlocks[i];

            currentBlock.transform.localPosition = targetLocalPos;

            Rigidbody2D blockRb = currentBlock.GetComponent<Rigidbody2D>();
            if (blockRb != null)
            {
                blockRb.position = currentBlock.transform.position;
                blockRb.linearVelocity = Vector2.zero;
            }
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