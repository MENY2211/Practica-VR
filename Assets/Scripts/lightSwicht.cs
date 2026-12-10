using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Apagador: cuando el jugador está dentro del trigger y presiona la tecla,
// se prenden o apagan todas las luces de la lista.
public class lightSwicht : MonoBehaviour
{
    [Header("Luces")]
    [SerializeField] List<GameObject> lights = new List<GameObject>(); // CAMBIO: antes "ligth" / "light"

    [Header("Input")]
    [SerializeField] InputAction lightInputAccion; // Asígnale una tecla en el Inspector (por ejemplo, E)

    [Header("Estado inicial")]
    [SerializeField] bool lightsOn = true;

    bool playerInside = false; // NUEVO: sabe si el jugador está cerca del apagador

    private void Start()
    {
        ApplyLights(); // Deja las luces en el estado inicial
    }

    private void OnEnable()
    {
        lightInputAccion.Enable();
    }

    private void OnDisable()
    {
        lightInputAccion.Disable();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            playerInside = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            playerInside = false;
    }

    // CAMBIO: la tecla se revisa en Update, no en OnTriggerStay.
    // OnTriggerStay corre en el ciclo de física y a veces "se pierde" el frame
    // en que presionaste la tecla.
    void Update()
    {
        if (playerInside && lightInputAccion.WasPressedThisFrame())
        {
            lightsOn = !lightsOn; // Alterna: si estaban prendidas se apagan, y al revés
            ApplyLights();
        }
    }

    void ApplyLights()
    {
        foreach (GameObject l in lights)
        {
            if (l != null)
                l.SetActive(lightsOn);
        }
    }
}