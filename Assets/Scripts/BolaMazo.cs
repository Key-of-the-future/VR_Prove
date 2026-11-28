using UnityEngine;

public class BolaMazo : MonoBehaviour
{
    public Mazo mazo;   // arrastra aqui el objeto raiz del mazo

    // se ejecuta mientras algo esta tocando la bola
    void OnTriggerStay(Collider other)
    {
        mazo.Golpear(other);
    }
}