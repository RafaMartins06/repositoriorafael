using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class MoverCubo : MonoBehaviour
{
    public float velocidadeFrente = 22f;
    public float velocidadeLado = 22f;
    public Rigidbody rb;

    public TMP_Text textoNotas;
    public TMP_Text textoVidas;

    [Header("Telas (Canvas)")]
    public GameObject canvasReiniciar;
    public GameObject canvasFim;

    [Header("Níveis")]
    public string nomeCenaNivel2 = "nivel2";

    [Header("Áudio")]
    public AudioSource som;
    public AudioClip somNota;
    public AudioClip somParede;

    [Range(0f, 1f)] public float volumeNota = 0.5f;
    [Range(0f, 1f)] public float volumeParede = 0.8f;

    int notas = 0;
    int vidas = 3;
    bool jogoAcabou = false;
    bool passouMeta = false;

    void Start()
    {
        Time.timeScale = 1f;
        if (rb == null) rb = GetComponent<Rigidbody>();
        if (som == null) som = GetComponent<AudioSource>();

        if (canvasReiniciar != null) canvasReiniciar.SetActive(false);
        if (canvasFim != null) canvasFim.SetActive(false);

        AtualizarTextos();
    }

    void FixedUpdate()
    {
        if (jogoAcabou || passouMeta) return;

        float lado = 0f;
        if (Input.GetKey(KeyCode.A)) lado = -velocidadeLado;
        if (Input.GetKey(KeyCode.D)) lado = velocidadeLado;

        rb.linearVelocity = new Vector3(lado, rb.linearVelocity.y, velocidadeFrente);

        if (transform.position.y < -10)
        {
            MostrarGameOver();
        }
    }

    private void OnCollisionEnter(Collision colisao)
    {
        if (jogoAcabou || passouMeta) return;

        if (colisao.gameObject.CompareTag("Barreira"))
        {
            vidas--;
            if (som != null && somParede != null) som.PlayOneShot(somParede, volumeParede);
            AtualizarTextos();

            Rigidbody rbParede = colisao.gameObject.GetComponent<Rigidbody>();
            if (rbParede == null)
                rbParede = colisao.gameObject.AddComponent<Rigidbody>();

            rbParede.isKinematic = false;
            rbParede.useGravity = true;
            colisao.gameObject.GetComponent<Collider>().enabled = false;
            Destroy(colisao.gameObject, 3f);

            if (vidas <= 0)
            {
                MostrarGameOver();
            }
        }
        else if (colisao.gameObject.CompareTag("MuroFim"))
        {
            jogoAcabou = true;
            if (canvasFim != null) canvasFim.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    private void OnTriggerEnter(Collider outro)
    {
        if (jogoAcabou || passouMeta) return;

        if (outro.CompareTag("Notas"))
        {
            notas++;
            if (som != null && somNota != null) som.PlayOneShot(somNota, volumeNota);
            AtualizarTextos();
            Destroy(outro.gameObject);
        }
        else if (outro.CompareTag("MetaNivel1"))
        {
            StartCoroutine(PassarParaNivel2());
        }
    }

    IEnumerator PassarParaNivel2()
    {
        passouMeta = true;
        yield return new WaitForSeconds(1.5f);
        SceneManager.LoadScene(nomeCenaNivel2);
    }

    void AtualizarTextos()
    {
        if (textoNotas != null) textoNotas.text = notas.ToString();
        if (textoVidas != null) textoVidas.text = vidas.ToString();
    }

    void MostrarGameOver()
    {
        jogoAcabou = true;
        if (canvasReiniciar != null) canvasReiniciar.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Reiniciar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
