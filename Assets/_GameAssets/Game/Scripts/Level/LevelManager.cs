using Com.Hapiga.CoffeeMoe.Renderers;
using UnityEngine;
using System.Collections;

namespace Com.Hapiga.CoffeeMoe.Manager
{
    public class LevelManager : MonoBehaviour
    {
        public GridBaseRenderer gridBaseRenderer;
        public GridObjectRenderer gridObjectRenderer;
        public GridFabricRenderer gridFabricRenderer;

        private LevelConfig currentLevelConfig;

        public void StartLevel(int levelIndex)
        {
            string configFile = $"Configs/Level_{levelIndex}";
            StartCoroutine(LoadLevelConfigWithRetry(configFile, 5, 0.5f));
        }

        private IEnumerator LoadLevelConfigWithRetry(string configFile, int maxRetry, float delay)
        {
            for (int i = 0; i < maxRetry; i++)
            {
                TextAsset jsonFile = Resources.Load<TextAsset>(configFile);
                if (jsonFile != null)
                {
                    currentLevelConfig = JsonUtility.FromJson<LevelConfig>(jsonFile.text);
                    if (currentLevelConfig != null)
                    {
                        //Debug.Log($"Load thành công LevelConfig sau {i + 1} lần thử!");

                        gridBaseRenderer.RenderBase(currentLevelConfig.sharedGrid);
                        gridObjectRenderer.RenderObjects(currentLevelConfig.sharedGrid);
                        gridFabricRenderer.RenderFabric(currentLevelConfig.fabricGrid);
                        yield break;
                    }
                }

                Debug.LogWarning($"Lần thử {i + 1}/{maxRetry} load config thất bại: {configFile}");
                yield return new WaitForSeconds(delay);
            }

            Debug.LogError($"Không load được LevelConfig sau {maxRetry} lần thử! {configFile}");
            // load default file
        }
    }
}




