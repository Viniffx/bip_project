using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Credits", menuName = "bip_project/Credits")]
public sealed class CreditsData : ScriptableObject
{
    [Serializable]
    public sealed class Section
    {
        public string title;
        [TextArea(1, 4)] public List<string> lines = new List<string>();
    }

    public List<Section> sections = new List<Section>();
}
