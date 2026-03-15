using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class Trigger : MonoBehaviour
{
    private bool attacking = false; // Define a variavel para o ataque
    private List<Collider2D> atingidos = new List<Collider2D>(); // Cria uma lista das colisões
    public List<BreakObj> breakObjs; // Cria uma lista dos objetos quebráveis 
    string[] names = {"Box1","Box2","Box3","Box4","Box5","Box6","Box7","Box8","Box9","Box10"}; // Define o nome dos itens quebráveis

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!attacking) return; // Vê se está atacando
        
        if (!other.CompareTag("Player")) // Vê se é o player
        {
            if (!atingidos.Contains(other)) // Vê se o objeto já foi atingido alguma vez
            {
                atingidos.Add(other); // Adiciona o objeto a lista de atingidos
                Debug.Log(other.gameObject.name + " entrou no trigger!"); // Debuga no console o nome do objeto atingido
                if (names.Contains(other.gameObject.name)) // Vê se o objeto está na lista (vê se é uma caixa)
                {
                    foreach (BreakObj obj in breakObjs) // Procura o objeto atingido na lista de caixas
                    {
                        if (obj.gameObject == other.gameObject) // Vê se os nomes são iguais
                        {
                            StartCoroutine(obj.BreakObject()); // "Quebra" o objeto
                        }
                    }                        
                }
                
            }
        }        
    }
    public void StartAttack()
    {
        attacking = true; // Define a variavel de ataque para que não inicie outro durante a animação
        atingidos.Clear(); // Limpa a lista de itens acertados durante a animação anterior
    }

    public void EndAttack()
    {
        attacking = false; // Define a variavel de ataque para que seja possivel atacar novamente
    }
}
