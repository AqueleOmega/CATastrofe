using UnityEngine;
using Unity.Mathematics;

public class IrAtePlayer : MonoBehaviour
{
    bool target = false;
    Transform player_transform;
    Rigidbody2D rb;

    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
    }
    // Update is called once per frame
    void Update()
    {
        {
            player_transform = GameObject.FindGameObjectWithTag("Player").transform;
            Vector2 vector_dist = player_transform.position - transform.position;
            Vector2 dist_norm = vector_dist.normalized;
            rb.linearVelocity = dist_norm * Variaveis.velocidade_xp;
        }
    }

    
}
