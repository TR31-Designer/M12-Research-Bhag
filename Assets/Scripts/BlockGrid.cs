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

        for (int x = 0; x < 6; x++)
        {
            for (int y = 0; y < 3; y++)
            {
                GameObject obj = Instantiate(block, Vector2.zero, Quaternion.identity, transform);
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