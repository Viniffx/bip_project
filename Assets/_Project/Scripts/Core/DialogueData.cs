using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DialogueData", menuName = "bip_project/Dialogue")]
public class DialogueData : ScriptableObject
{
    public string speakerName;

    [TextArea]
    public List<string> lines = new List<string>();

    public bool unlocksLightPulse;
}
