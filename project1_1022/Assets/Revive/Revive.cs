using UnityEngine;
using TMPro;
using System.Collections;

public class PlayerRespawn : MonoBehaviour
{
    [Header("掉落检测与复活设置")]
    public float fallThresholdY = -10f;      // 掉落判定高度
    public float respawnDelay = 3f;          // 掉落后等待时间
    public Transform respawnPoint;           // 可选固定复活点

    [Header("UI 设置")]
    public TextMeshProUGUI respawnText;      // 拖入角色头顶的 TMP

    [Header("文字跟随偏移")]
    public Vector3 textOffset = new Vector3(0, 1.5f, 0); // 文字相对于角色的偏移

    private Vector3 lastSafePosition;        
    private bool isRespawning = false;
    private PlayerController playerController;
    private Rigidbody2D rb;

    void Start()
    {
        lastSafePosition = transform.position;
        playerController = GetComponent<PlayerController>();
        rb = GetComponent<Rigidbody2D>();

        if (respawnText != null)
            respawnText.gameObject.SetActive(false);
    }

    void Update()
    {
        // 让倒计时文字跟随角色
        if (respawnText != null && respawnText.gameObject.activeSelf)
        {
            respawnText.transform.position = Camera.main.WorldToScreenPoint(transform.position + textOffset);
        }

        // 检测掉落
        if (transform.position.y < fallThresholdY && !isRespawning)
        {
            StartCoroutine(RespawnAfterDelay());
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // 当脚着地时记录安全点
        foreach (var contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                lastSafePosition = transform.position;
                break;
            }
        }
    }

    IEnumerator RespawnAfterDelay()
    {
        isRespawning = true;

        // 暂停移动控制
        if (playerController != null)
            playerController.enabled = false;

        // 暂停重力和速度
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.gravityScale = 0;
        }

        // 显示倒计时文字
        if (respawnText != null)
        {
            respawnText.gameObject.SetActive(true);

            for (int i = (int)respawnDelay; i > 0; i--)
            {
                respawnText.text = $"Respawning in {i}...";
                yield return new WaitForSeconds(1f);
            }

            respawnText.gameObject.SetActive(false);
        }
        else
        {
            yield return new WaitForSeconds(respawnDelay);
        }

        // 回到安全位置
        if (respawnPoint != null)
            transform.position = respawnPoint.position;
        else
            transform.position = lastSafePosition;

        // 恢复重力和控制
        if (rb != null)
            rb.gravityScale = 1;

        if (playerController != null)
            playerController.enabled = true;

        isRespawning = false;
    }

    // 可视化安全点
    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawSphere(lastSafePosition, 0.2f);
    }
}
