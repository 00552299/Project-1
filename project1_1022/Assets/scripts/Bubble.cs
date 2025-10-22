using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Collider2D))]
public class Bubble : MonoBehaviour
{
    public float fadeTime = 0.25f;

    private SpriteRenderer sr;
    private Collider2D col;
    private bool activeForClick = false;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }

    public void EnableBubble()
    {
        gameObject.SetActive(true);
        activeForClick = true;
        if (sr != null) sr.color = new Color(1f, 1f, 1f, 1f);
        if (col != null) col.enabled = true;
    }

    private void OnMouseDown()
    {
        if (!activeForClick) return;
        activeForClick = false;
        if (col != null) col.enabled = false;
        StartCoroutine(FadeAndHide());
    }

    private IEnumerator FadeAndHide()
    {
        if (sr != null)
        {
            float t = 0f;
            Color start = sr.color;
            while (t < fadeTime)
            {
                t += Time.deltaTime;
                float a = Mathf.Lerp(start.a, 0f, t / fadeTime);
                sr.color = new Color(start.r, start.g, start.b, a);
                yield return null;
            }
        }

        gameObject.SetActive(false);
    }
}