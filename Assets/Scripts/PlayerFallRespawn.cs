using UnityEngine;

public class PlayerFallRespawn : MonoBehaviour
{
    [Header("Respawn")]
    public Transform respawnPoint;

    [Header("Fall Limit")]
    public float fallLimitY = -10f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (transform.position.y <= fallLimitY)
        {
            RespawnPlayer();
        }
    }

    public void RespawnPlayer()
    {
        if (respawnPoint != null)
        {
            transform.position = respawnPoint.position;
        }
        else
        {
            transform.position = Vector3.zero;
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        Debug.Log("Player jatuh ke bawah map dan respawn.");
    }
}