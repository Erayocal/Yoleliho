using System.Collections.Generic;
using UnityEngine;

// 1. Word Data (Holds single word info)
[CreateAssetMenu(fileName = "NewWord", menuName = "Game/Word Data")]
public class WordSO : ScriptableObject
{
    public string wordText;       // The target word
    public string pronunciationTip; // Hint text 
    public AudioClip exampleAudio;  // Optional: Native pronunciation audio
    public Sprite wordImage;
}

// 2. Level Data (Holds list of words)
[CreateAssetMenu(fileName = "NewLevel", menuName = "Game/Level Data")]
public class LevelSO : ScriptableObject
{
    public string levelName;      // e.g., "Level 1 - Fruits"
    public List<WordSO> words;    // List of words in this level
}