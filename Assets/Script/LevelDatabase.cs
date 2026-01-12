using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelDatabase", menuName = "Ice Game/Level Database")]
public class LevelDatabase : ScriptableObject
{
    [System.Serializable]
    public class LevelInfo
    {
        public int levelNumber;
        public string levelName;
        public GameObject levelPrefab;
        public Sprite levelThumbnail;
        [HideInInspector] public bool isUnlocked = false;
    }
    
    [Header("=== TẤT CẢ CÁC LEVEL ===")]
    public List<LevelInfo> allLevels = new List<LevelInfo>();
    
    public LevelInfo GetLevel(int levelNumber)
    {
        return allLevels.Find(l => l.levelNumber == levelNumber);
    }
    
    public int GetTotalLevels()
    {
        return allLevels.Count;
    }
    
    public LevelInfo GetNextLevel(int currentLevel)
    {
        if (currentLevel < allLevels.Count)
        {
            return allLevels[currentLevel]; // Next level index
        }
        return null;
    }
}