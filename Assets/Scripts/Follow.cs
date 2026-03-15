using UnityEngine;

public class Follow : MonoBehaviour
{
    public Transform Object;
    private void LateUpdate()
    {
        transform.position = new Vector3(Object.position.x, Object.position.y, transform.position.z); // Faz a posição ser igual a do objeto alvo, settado pela linha 5
    }
}
