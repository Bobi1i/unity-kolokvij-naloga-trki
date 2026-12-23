using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EventLog : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI text;
    [SerializeField] int maxLines = 8;

    static EventLog instance;
    readonly Queue<string> lines = new();

    void Awake() => instance = this;

    public static void Add(string line)
    {
        if (instance == null) return;
        instance.lines.Enqueue($"{Time.time:F2}s  {line}");
        while (instance.lines.Count > instance.maxLines)
            instance.lines.Dequeue();
        instance.text.text = string.Join("\n", instance.lines);
    }
}
