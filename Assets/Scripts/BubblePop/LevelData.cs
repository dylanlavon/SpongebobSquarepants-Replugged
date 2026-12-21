using UnityEngine;

[CreateAssetMenu(fileName = "Level_01", menuName = "BubblePop/Level Data")]
public class LevelData : ScriptableObject
{
    public int stageNumber = 1;

    [Tooltip("Each string is one row from top to bottom. Use '.' for empty spaces.")]
    public string[] layout = new string[]
    {
        "SRRRRRRRRRRS",
        "GSRYYYYYYRSG",
        "GGSRYGGYRSGG",
        "GGGGGGGGGGGG"
    };
}
