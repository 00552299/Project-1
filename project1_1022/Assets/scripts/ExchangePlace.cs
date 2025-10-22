//csharp
using UnityEngine;
using System.Linq;

[RequireComponent(typeof(Collider2D))]
public class ExchangePlace : MonoBehaviour
{
    public float swapCooldown = 0.5f;
    private static float lastSwapTime = -10f;

    private void Start()
    {
        var col = GetComponent<Collider2D>();
        if (col != null)
        {
            Debug.Log($"ExchangePlace: 脚本启用在 {gameObject.name}，Collider 同级，IsTrigger={col.isTrigger}");
            return;
        }

        Debug.LogWarning($"ExchangePlace: 脚本启用在 {gameObject.name}，未找到同级 Collider2D。若 Collider2D 在子物体，请把它移到同级或手动添加 `TriggerForwarder2D`（若你需要事件转发）。");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        HandleEnter(other, "OnTriggerEnter2D");
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider != null) HandleEnter(collision.collider, "OnCollisionEnter2D");
    }

    private void HandleEnter(Collider2D other, string source)
    {
        Debug.Log($"ExchangePlace: {source} 触发 {other.gameObject.name}");

        if (!other.CompareTag("Player"))
        {
            Debug.Log($"ExchangePlace: 触发者不是 Player：{other.gameObject.name}");
            return;
        }

        if (Time.time - lastSwapTime < swapCooldown)
        {
            Debug.Log("ExchangePlace: 冷却中");
            return;
        }

        var players = GameObject.FindGameObjectsWithTag("Player");
        if (players == null || players.Length < 2)
        {
            Debug.Log("ExchangePlace: 未找到足够的 Player");
            return;
        }

        GameObject otherPlayer = players.FirstOrDefault(p => p != other.gameObject);
        if (otherPlayer == null)
        {
            Debug.Log("ExchangePlace: 未找到另一个 Player");
            return;
        }

        Debug.Log($"ExchangePlace: 触发者 {other.gameObject.name} 与 {otherPlayer.name} 交换位置");

        Vector3 posA = other.transform.position;
        Vector3 posB = otherPlayer.transform.position;

        other.transform.position = posB;
        otherPlayer.transform.position = posA;

        var rbA = other.GetComponent<Rigidbody2D>();
        if (rbA != null)
        {
            rbA.linearVelocity = Vector2.zero;
            rbA.angularVelocity = 0f;
        }
        var rbB = otherPlayer.GetComponent<Rigidbody2D>();
        if (rbB != null)
        {
            rbB.linearVelocity = Vector2.zero;
            rbB.angularVelocity = 0f;
        }

        lastSwapTime = Time.time;
    }
}
