using UnityEngine;

public class HelloBip : MonoBehaviour
{
    public bool debugLogs = false;

    private void Start()
    {
        if (debugLogs)
            Debug.Log("Olá, Bip! A IA está conectada.");
    }
}
