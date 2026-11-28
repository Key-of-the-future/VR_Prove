using UnityEngine;

public class Mazo : MonoBehaviour
{
    public int danio = 3;                    // danio de cada golpe
    public float duracionGiro = 1.5f;        // segundos que gira
    public float tiempoEntreGiros = 1f;      // descanso antes de poder girar otra vez
    public float tiempoEntreGolpes = 0.4f;   // para no golpear en cada frame

    public Animator animador;                // Animator del mazo
    public AudioSource sonidoGiro;
    public AudioSource sonidoGolpe;

    private bool girando = false;
    private float finGiro;
    private float proximoGiro;
    private float proximoGolpe;


    // se llama desde el XR Grab Interactable > Activated (el gatillo)
    public void Girar()
    {
        if (girando) return;
        if (Time.time < proximoGiro) return;

        girando = true;
        finGiro = Time.time + duracionGiro;

        if (animador != null) animador.SetBool("Girando", true);
        if (sonidoGiro != null) sonidoGiro.Play();
    }

    void Update()
    {
        // cuando se acaba el tiempo, deja de girar
        if (girando && Time.time >= finGiro)
        {
            girando = false;
            proximoGiro = Time.time + tiempoEntreGiros;

            if (animador != null) animador.SetBool("Girando", false);
        }
    }

    // la llama BolaMazo cuando la bola toca algo
    public void Golpear(Collider otro)
    {
        if (!girando) return;                   // solo hace danio mientras gira
        if (Time.time < proximoGolpe) return;   // espera entre golpes

        EnemyHealth enemigo = otro.GetComponentInParent<EnemyHealth>();
        if (enemigo == null) return;

        proximoGolpe = Time.time + tiempoEntreGolpes;
        enemigo.RecibirDanio(danio);

        if (sonidoGolpe != null) sonidoGolpe.Play();
    }
}