using UnityEngine;

public class SpoolBarrel : MonoBehaviour
{
    public int gridX;
    public int gridY;

    public void SetGridPosition(int x, int y)
    {
        gridX = x;
        gridY = y;

        // Sắp xếp thứ tự hiển thị (hàng dưới vẽ trước, hàng trên vẽ sau)
        GetComponent<SpriteRenderer>().sortingOrder = -y;
    }
}
