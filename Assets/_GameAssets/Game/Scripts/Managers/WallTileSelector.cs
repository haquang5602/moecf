using UnityEngine;

namespace Com.Hapiga.CoffeeMoe.Renderers
{
    public class WallTileSelector : MonoBehaviour
    {
        [Header("Wall Sprites")]

        [Tooltip("Ô đơn lẻ, không có ô liền kề nào")]
        public Sprite wallSingle;

        [Tooltip("Ô tường dọc (trên hoặc dưới)")]
        public Sprite wallVertical;

        [Tooltip("Ô tường ngang (trái hoặc phải)")]
        public Sprite wallHorizontal;

        [Tooltip("Góc trên trái (top-left corner)")]
        public Sprite wallCornerTL;

        [Tooltip("Góc trên phải (top-right corner)")]
        public Sprite wallCornerTR;

        [Tooltip("Góc dưới trái (bottom-left corner)")]
        public Sprite wallCornerBL;

        [Tooltip("Góc dưới phải (bottom-right corner)")]
        public Sprite wallCornerBR;

        [Tooltip("Tường chữ thập (có 4 ô liền kề)")]
        public Sprite wallCross;

        [Tooltip("T hình chữ T hướng lên (có ô trái, phải, trên)")]
        public Sprite wallTUp;

        [Tooltip("T hình chữ T hướng xuống (có ô trái, phải, dưới)")]
        public Sprite wallTDown;

        [Tooltip("T hình chữ T hướng trái (có ô trên, dưới, trái)")]
        public Sprite wallTLeft;

        [Tooltip("T hình chữ T hướng phải (có ô trên, dưới, phải)")]
        public Sprite wallTRight;

        [Tooltip("Ô đầy đủ, tất cả 4 hướng đều có ô liền kề")]
        public Sprite wallFull;

        public Sprite WallSpriteFromMask(int mask)
        {
            switch (mask)
            {
                case 0: return wallSingle;
                case 1: return wallVertical;
                case 4: return wallVertical;
                case 5: return wallVertical;
                case 2: return wallHorizontal;
                case 8: return wallHorizontal;
                case 10: return wallHorizontal;
                case 3: return wallCornerTR;
                case 6: return wallCornerBR;
                case 12: return wallCornerBL;
                case 9: return wallCornerTL;
                case 7: return wallTRight;
                case 11: return wallTUp;
                case 13: return wallTLeft;
                case 14: return wallTDown;
                case 15: return wallFull;
                default: return wallSingle;
            }
        }

        public int CalculateMask(int[,] map, int x, int y)
        {
            int mask = 0;
            if (y > 0 && map[y - 1, x] == 0) mask |= 1;        
            if (x < map.GetLength(1) - 1 && map[y, x + 1] == 0) mask |= 2;
            if (y < map.GetLength(0) - 1 && map[y + 1, x] == 0) mask |= 4; 
            if (x > 0 && map[y, x - 1] == 0) mask |= 8;         
            return mask;
        }
    }
}
