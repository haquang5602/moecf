using UnityEngine;

namespace Com.Hapiga.CoffeeMoe.SpoolSlot
{
    [CreateAssetMenu(fileName = "SpoolFillSpriteDatabase", menuName = "CoffeeMoe/SpoolFillSpriteDatabase")]
    public class SpoolFillSpriteDatabase : ScriptableObject
    {
        [System.Serializable]
        public struct SpoolFillEntry
        {
            public int id;
            public Sprite sprite;
        }

        [SerializeField] private SpoolFillEntry[] entries;

        public Sprite GetSpriteForId(int id)
        {
            foreach (var e in entries)
            {
                if (e.id == id)
                    return e.sprite;
            }
            return null;
        }
    }
}
