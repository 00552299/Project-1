using System.Collections;
using UnityEngine;

public class PopUpBubbles : MonoBehaviour
{
    [Header("Group A (秒)")]
    public GameObject[] groupA;
    public float minDelayA = 1f;
    public float maxDelayA = 3f;

    [Header("Group B (秒)")]
    public GameObject[] groupB;
    public float minDelayB = 5f;
    public float maxDelayB = 7f;

    void Start()
    {
        StartGroup(groupA, minDelayA, maxDelayA);
        StartGroup(groupB, minDelayB, maxDelayB);
    }

    private void StartGroup(GameObject[] group, float minDelay, float maxDelay)
    {
        if (group == null || group.Length == 0) return;

        foreach (var b in group)
        {
            if (b != null) b.SetActive(false);
            StartCoroutine(ShowAfterRandomDelay(b, minDelay, maxDelay));
        }
    }

    private IEnumerator ShowAfterRandomDelay(GameObject bubble, float minDelay, float maxDelay)
    {
        if (bubble == null) yield break;
        float delay = Random.Range(minDelay, maxDelay);
        yield return new WaitForSeconds(delay);

        bubble.SetActive(true);

        var col = bubble.GetComponent<Collider2D>();
        if (col != null) col.enabled = true;

        var bubbleScript = bubble.GetComponent<Bubble>();
        if (bubbleScript != null) bubbleScript.EnableBubble();
    }
}