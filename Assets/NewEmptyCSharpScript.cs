using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    // Velocidade de movimento para a frente (podes ajustar no Inspector)
    public float velocidade = 6f;

    void Update()
    {
        // Move o objeto para a frente continuamente
        transform.Translate(Vector3.forward * velocidade * Time.deltaTime);
    }
}