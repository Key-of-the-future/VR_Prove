using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;

public class Weapon : MonoBehaviour
{
    public InputActionAsset inputActionAsset;

    public Transform puntaCanon;      // punta del canon (de aqui sale el rayo)
    public float alcance = 50f;       // distancia maxima del disparo
    public int danio = 1;             // danio de cada bala
    public float fireRate = 0.3f;     // segundos entre un disparo (o rafaga) y el siguiente
    // NUEVO: rafaga
    public int disparosPorRafaga = 1;        // 1 = pistola, 3 = FAMAS
    public float tiempoEntreBalas = 0.08f;   // pausa entre bala y bala dentro de la rafaga
    public int tamanoCargador = 15;
    public int reservaMaxima = 60;
    public float tiempoRecarga = 3f;  // ponle la duracion de tu animacion de recarga
    public bool restaurarReservaAlAgotarse = true;
    public int balasPorCaja = 10;   // balas que le da una caja de municion a ESTA arma

    public AudioSource sonidoDisparo;
    public AudioSource sonidoClicVacio;
    public AudioSource sonidoRecarga;

    public ParticleSystem fogonazo;         // particula en la punta del canon
    public Animator animador;               // Animator del arma (puede quedar vacio)
    public HapticImpulsePlayer vibracion;   // el Haptic Impulse Player del control derecho
    public TMP_Text textoMunicion;   // el texto de ESTA arma (Canvas World Space hijo del arma)
    public float fuerzaVibracion = 0.6f;    // de 0 a 1
    public float duracionVibracion = 0.1f;  // en segundos

    // las balas actuales
    public int balasCargador;
    public int balasReserva;

    private InputAction _reload;
    private float _nextFireTime;
    private bool recargando = false;
    private float finRecarga;           // momento en que termina la recarga
    private bool enMano = false;        // true mientras el jugador tiene el arma agarrada
    private bool rafagaEnCurso = false; // true mientras salen las balas de una rafaga

    void Start()
    {
        InputActionMap mapa = inputActionAsset.FindActionMap("Player");
        _reload = mapa.FindAction("Reload");
        mapa.Enable();

        balasCargador = tamanoCargador;
        balasReserva = reservaMaxima;
        ActualizarUI();   // muestra las balas iniciales en el texto del arma
    }

    void OnDisable()
    {
        // por si se desactiva el arma a media rafaga
        rafagaEnCurso = false;
    }

    void Update()
    {
        // si la partida ya termino, el arma no hace nada
        if (GameManager.Instance != null && GameManager.Instance.PartidaTerminada)
        {
            return;
        }

        // si la reserva llega a 0, se restaura al maximo
        if (restaurarReservaAlAgotarse && balasReserva == 0)
        {
            balasReserva = reservaMaxima;
            ActualizarUI();
        }

        // la recarga termina cuando pasa el tiempo
        if (recargando && Time.time >= finRecarga)
        {
            TerminarRecarga();
        }

        // el boton de recarga solo funciona si tienes el arma en la mano
        if (enMano && _reload.triggered)
        {
            Recargar();
        }
    }

    // se llama desde el XR Grab Interactable > Select Entered (cuando agarras el arma)
    public void Agarrar()
    {
        enMano = true;
        ActualizarUI();   // muestra la municion de ESTA arma en el HUD
    }

    // se llama desde el XR Grab Interactable > Select Exited (cuando sueltas el arma)
    public void Soltar()
    {
        enMano = false;
    }

    // se llama desde el XR Grab Interactable > Activated (el gatillo)
    public void Disparar()
    {
        if (recargando) return;
        if (rafagaEnCurso) return;
        if (Time.time < _nextFireTime) return;

        _nextFireTime = Time.time + fireRate;
        StartCoroutine(Rafaga());
    }

    // dispara "disparosPorRafaga" balas, una tras otra
    IEnumerator Rafaga()
    {
        rafagaEnCurso = true;

        // la animacion de disparo se activa una vez por rafaga
        if (animador != null && balasCargador > 0)
        {
            animador.SetTrigger("Disparo");
        }

        for (int i = 0; i < disparosPorRafaga; i++)
        {
            bool salioBala = DispararUnaBala();
            if (!salioBala) break;   // sin balas, la rafaga se corta

            yield return new WaitForSeconds(tiempoEntreBalas);
        }

        rafagaEnCurso = false;
    }

    // dispara una bala. Devuelve true si salio, false si no habia balas
    bool DispararUnaBala()
    {
        // cargador vacio: solo suena el clic
        if (balasCargador <= 0)
        {
            sonidoClicVacio.Play();
            return false;
        }

        balasCargador--;
        sonidoDisparo.Play();
        ActualizarUI();

        // efectos: particula y vibracion del control
        if (fogonazo != null) fogonazo.Play();
        if (vibracion != null) vibracion.SendHapticImpulse(fuerzaVibracion, duracionVibracion);

        // el rayo sale de la punta del canon hacia donde apunta el arma
        RaycastHit hit;
        if (Physics.Raycast(puntaCanon.position, puntaCanon.forward, out hit, alcance))
        {
            EnemyHealth enemigo = hit.collider.GetComponentInParent<EnemyHealth>();
            if (enemigo != null)
            {
                enemigo.RecibirDanio(danio);
            }
        }
        return true;
    }

    public void Recargar()
    {
        if (recargando) return;
        if (rafagaEnCurso) return;
        if (balasCargador >= tamanoCargador) return;
        if (balasReserva <= 0) return;

        recargando = true;
        finRecarga = Time.time + tiempoRecarga;
        sonidoRecarga.Play();

        if (animador != null)
        {
            animador.SetTrigger("Recarga");
        }
    }

    // termina la recarga (la llama el Update cuando pasa el tiempo)
    public void TerminarRecarga()
    {
        if (!recargando) return;   // si no se esta recargando, no hace nada

        int faltan = tamanoCargador - balasCargador;
        int pasan = faltan;
        if (balasReserva < faltan)
        {
            pasan = balasReserva;
        }

        balasCargador = balasCargador + pasan;
        balasReserva = balasReserva - pasan;
        recargando = false;
        ActualizarUI();
    }

    public bool SinBalas()
    {
        return balasCargador == 0 && balasReserva == 0;
    }

    // la usa AmmoPickup al recoger una caja
    public void AgregarReserva(int cantidad)
    {
        balasReserva = balasReserva + cantidad;
        if (balasReserva > reservaMaxima)
        {
            balasReserva = reservaMaxima;
        }
        ActualizarUI();
    }

    // la usa AmmoPickup: suma las balas que da una caja para ESTA arma
    public void AgregarCaja()
    {
        AgregarReserva(balasPorCaja);
    }

    // la usa PistolLine para dibujar la linea de la pistola
    public Vector3 PuntoDeMira()
    {
        RaycastHit hit;
        if (Physics.Raycast(puntaCanon.position, puntaCanon.forward, out hit, alcance))
        {
            return hit.point;
        }
        return puntaCanon.position + puntaCanon.forward * alcance;
    }

    // escribe las balas en el texto de esta arma: cargador/reserva
    void ActualizarUI()
   {
    if (textoMunicion != null)
    {
        textoMunicion.text = balasCargador + "/" + balasReserva;
    }
}
}