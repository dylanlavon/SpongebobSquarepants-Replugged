using System;
using System.Collections.Generic;
using UnityEditor.Overlays;
using UnityEngine;

public class LevelLoader : MonoBehaviour
{
    [Serializable]
    public struct TileMapping
    {
        public char symbol;
        public GameObject prefab;
    }

    [Header("Level Configuration")]
    [SerializeField] private LevelData currentLevel;
    [SerializeField] private TileMapping[] tileMappings;

    [Header("Grid Layout")]
    [SerializeField] private Vector2 gridOrigin = new Vector2(-7.5f, 6.5f); // Center of top left bubble
    [SerializeField] private Vector2 cellSize = new Vector2(1f, 1f); // Spacing between each bubble
    [SerializeField] private Transform gridContainer;

    private Dictionary<char, GameObject> prefabLookup;

    private void Awake()
    {
        prefabLookup = new Dictionary<char, GameObject>();
        foreach (TileMapping mapping in tileMappings)
        {
            if (!prefabLookup.ContainsKey(mapping.symbol) &&  mapping.prefab != null)
            {
                prefabLookup.Add(mapping.symbol, mapping.prefab);
            }
        }
    }

    private void Start()
    {
        if (currentLevel != null)
        {
            LoadLevel(currentLevel);
        }
    }

    public void LoadLevel(LevelData level)
    {
        ClearGrid();

        for (int row = 0; row < level.layout.Length; row++)
        {
            string line = level.layout[row];

            for (int col = 0; col < line.Length; col++)
            {
                char symbol = line[col];
                if (symbol == '.' || symbol == ' ') continue;

                if (prefabLookup.TryGetValue(symbol, out GameObject prefab))
                {
                    Vector2 spawnPos = new Vector2(
                        gridOrigin.x + (col * cellSize.x),
                        gridOrigin.y - (row * cellSize.y)
                    );

                    Instantiate(prefab, spawnPos, Quaternion.identity, gridContainer);
                }
            }
        }
    }

    public void ClearGrid()
    {
        if (gridContainer == null) return;

        for (int i = gridContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(gridContainer.GetChild(i).gameObject);
        }
    }
}
