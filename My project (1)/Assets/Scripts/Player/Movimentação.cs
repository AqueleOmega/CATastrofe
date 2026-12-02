using UnityEngine;
using UnityEngine.InputSystem;

public class Movimentação : MonoBehaviour
{
    Vector2 input;
    public Rigidbody2D rb;
    float velocidade = Variaveis.velocidade_player;

    private Animator animator;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Input(InputAction.CallbackContext context)
    {
        input = context.ReadValue<Vector2>();
    }

    void Update()
    {
        rb.linearVelocity = input * velocidade;
        bool estaAndando = input.sqrMagnitude > 0.01f;
        animator.SetBool("isRunning", estaAndando);
        if (input.x < -0.01f)
        {
            spriteRenderer.flipX = true;
        }
        else if (input.x > 0.01f)
        {
            spriteRenderer.flipX = false;
        }
    }
}
