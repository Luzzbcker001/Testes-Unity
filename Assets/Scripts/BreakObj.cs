using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections;

public class BreakObj : MonoBehaviour
{
    private TilemapRenderer tilemapRenderer; // Declara uma variavel para o visual
    private BoxCollider2D box; // Declara uma variavel para a colisão
    void Start()
    {
        tilemapRenderer = GetComponent<TilemapRenderer>(); // Define uma variavel para o visual
        box = GetComponent<BoxCollider2D>(); // Define uma variavel para o colisor
    }
    public IEnumerator BreakObject() // IEnumerator permite o codigo ser pausado durante o funcionamento
    {
        Debug.Log(gameObject.name + " quebrou!!");
        tilemapRenderer.enabled = false; // Desativa o visual
        box.enabled = false; // Desativa a hitbox

        yield return new WaitForSeconds(4f); // Espera 4 segundos

        Debug.Log(gameObject.name + " foi concertado!!");
        tilemapRenderer.enabled = true; // Ativa o visual
        box.enabled = true; // Desativa o visual
    }
}
