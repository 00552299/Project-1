using UnityEngine;
using UnityEngine.UI;

public class ProgressTracker : MonoBehaviour
{
    public Transform startPoint;
    public Transform endPoint;
    public Slider progressBar;

    void Update()
    {
        if (startPoint == null || endPoint == null || progressBar == null)
            return;

        float totalDistance = Vector3.Distance(startPoint.position, endPoint.position);
        float currentDistance = Vector3.Distance(transform.position, endPoint.position);
        float progress = Mathf.Clamp01(1 - currentDistance / totalDistance);
        progressBar.value = progress;
    }
}