using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    // Movimento
    public float velocidade = 5f; // Define a velocidade
    private Rigidbody2D rb; // Declara uma variavel para o Rigidbody

    private Vector2 movimento; // Declara uma variavel prévia para o movimento

    // Câmera
    private Vector2 mouseTela; // Declara uma variavel para a posição do mouse na tela do jogador
    private Vector3 mouseMundo; // Declara uma variavel para a posição do mouse no mundo do jogo
    private Vector2 direcao; // Declara uma variavel para a direção onde o player deve olhar
    private float angulo; // Declara uma variavel para o angulo em que o player deve olhar

    // Animação
    private Animator playerAnim; // Declara uma variavel para o Animator
    private bool isWalking; // Declara uma variavel para a condição de andar da animação
    private AnimatorStateInfo state; // Declara uma variavel para verificar a animação atual
    private int attackHash; // Declara uma variavel para o hash da condição

    // Ataque
    public Trigger attackTrigger; // Chama o código Trigger

    void Start() // Roda no inicio do jogo
    {
        rb = GetComponent<Rigidbody2D>(); // Define o Rigidbody
        playerAnim = GetComponent<Animator>(); // Define o Animator 
        isWalking = false; // Define a condição inicial de animação
    }

    void Update() // Roda a cada frame
    {
        Move(); // Ativa o movimento
        Aim(); // Ativa a mira
        Attack(); // Ativa o ataque
    }

    void Move()
    {
        movimento = Vector2.zero; // Zera a variavel movimento

        if (Keyboard.current.wKey.isPressed) movimento.y = 1; // Verifica se a tecla W está sendo pressionada
        if (Keyboard.current.sKey.isPressed) movimento.y = -1; // Verifica se a tecla S está sendo pressionada
        if (Keyboard.current.dKey.isPressed) movimento.x = 1; // Verifica se a tecla D está sendo pressionada
        if (Keyboard.current.aKey.isPressed) movimento.x = -1; // Verifica se a tecla A está sendo pressionada

        movimento = movimento.normalized; // Normaliza o movimento

        isWalking = movimento != Vector2.zero; // Verifica se o player está se movendo
        playerAnim.SetBool("isWalking", isWalking); // Define a animação para o estado do player

        rb.linearVelocity = velocidade * movimento; // Move o player
    }

    void Aim()
    {
        if (Mouse.current != null) // Verifica se existe um mouse conectado
        {
            mouseTela = Mouse.current.position.ReadValue(); // Define a posição do mouse na tela
            mouseMundo = Camera.main.ScreenToWorldPoint(mouseTela); // Define a posição do mouse em relação ao mundo

            direcao = mouseMundo - transform.position; // Define a direção do mouse em relação ao jogador

            angulo = Mathf.Atan2(direcao.y, direcao.x) * Mathf.Rad2Deg; // Define o angulo em que o jogador deve olhar

            transform.rotation = Quaternion.Euler(0f, 0f, angulo); // Mexe a visão do jogador
        }
    }

    void Attack()
    {
        attackHash = Animator.StringToHash("Attack"); // Define um hash para o Animator
        state = playerAnim.GetCurrentAnimatorStateInfo(0); // Define o estado da animação
        if (Mouse.current.leftButton.wasPressedThisFrame && state.shortNameHash != attackHash) // Verifica se o botão esquerdo do mouse está sendo precionado e se a animação atual não é a de ataque
        {
            playerAnim.SetTrigger("Attack"); // Roda a animação de ataque 
            attackTrigger.StartAttack(); // Roda o código de ataque
        }
    }
    void EndAttack()
    {
        attackTrigger.EndAttack(); // Roda o codigo de fim de ataque
    }
}
