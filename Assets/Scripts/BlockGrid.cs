using System.Collections.Generic;
using UnityEngine;

public class BlockGrid : MonoBehaviour
{
    public GameObject block;
    public int columns = 6;
    public int rows = 3;
    public float spacing = 1.2f;
    public float yOffset = 1.5f;

    public float minScale = 0.5f;
    public float maxScale = 1.4f;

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

        float centerX = -((columns - 1) * spacing) * 0.5f;
        float centerY = -((rows - 1) * spacing) * 0.5f + yOffset;
        transform.localPosition = new Vector3(centerX, centerY, transform.localPosition.z);

        for (int x = 0; x < columns; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                GameObject obj = Instantiate(block, Vector2.zero, Quaternion.identity, transform);

                float scaleFactor = Random.Range(minScale, maxScale);
                obj.transform.localScale = block.transform.localScale * scaleFactor;

                obj.transform.localPosition = new Vector2(x * spacing, y * spacing);
                blocks.Add(obj);
            }
        }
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