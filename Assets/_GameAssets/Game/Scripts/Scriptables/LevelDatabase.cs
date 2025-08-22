using UnityEngine;

namespace Com.Hapiga.CoffeeMoe.Data
{
    [CreateAssetMenu(fileName = "LevelDatabase", menuName = "Game/Level Database")]
    public class LevelDatabase : ScriptableObject
    {
        public GameObject[] levels;
    }
}