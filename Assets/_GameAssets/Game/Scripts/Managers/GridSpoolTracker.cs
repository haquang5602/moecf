using Com.Hapiga.CoffeeMoe.Renderers;
using System.Collections.Generic;
using UnityEngine;

public class GridSpoolTracker : MonoBehaviour
{
    private GridObjectRenderer gridRenderer;
    private int row, col;

    public void Init(GridObjectRenderer renderer, int r, int c)
    {
        gridRenderer = renderer;
        row = r;
        col = c;
    }

    private void OnDestroy()
    {
        //if (gridRenderer != null)
        //    gridRenderer.NotifyCellEmpty(row, col);
    }
}  
