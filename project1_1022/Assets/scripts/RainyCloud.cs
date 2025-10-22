using UnityEngine;

public class RainyCloud : MonoBehaviour
{
    [Tooltip("要显示的 UI 图片对象（直接拖入 Canvas 下的 Image 的 GameObject）")]
    public GameObject uiImageObject;

    [Tooltip("是否在 Start 时确保 UI 图片为隐藏")]
    public bool ensureHiddenOnStart = true;

    [Tooltip("触发一次后是否只生效一次")]
    public bool onlyOnce = true;

    private bool triggered = false;

    void Start()
    {
        if (uiImageObject != null && ensureHiddenOnStart)
            uiImageObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        HandleCollision(other.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider != null)
            HandleCollision(collision.collider.gameObject);
    }

    private void HandleCollision(GameObject other)
    {
        if (triggered && onlyOnce) return;
        if (!other.CompareTag("Player")) return;

        if (uiImageObject != null)
            uiImageObject.SetActive(true);

        triggered = true;
    }
}