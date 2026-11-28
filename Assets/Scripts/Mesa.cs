using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class SelectorArmas : MonoBehaviour
{
    public GameObject[] armas;   // las 3 armas que estan sobre la mesa

    private bool yaElegida = false;

    void Update()
    {
        if (yaElegida) return;

        // revisa cada arma: si alguna esta agarrada, esa es la elegida
        for (int i = 0; i < armas.Length; i++)
        {
            XRGrabInteractable grab = armas[i].GetComponent<XRGrabInteractable>();

            if (grab != null && grab.isSelected)
            {
                ElegirArma(i);
                return;
            }
        }
    }

    void ElegirArma(int numero)
    {
        yaElegida = true;
        Debug.Log("Arma elegida: " + armas[numero].name);

        // desactiva todas las armas menos la elegida
        for (int i = 0; i < armas.Length; i++)
        {
            if (i != numero)
            {
                armas[i].SetActive(false);
            }
        }

        // avisa al GameManager que ya puede empezar la partida
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ArmaElegida = true;
        }
    }
}