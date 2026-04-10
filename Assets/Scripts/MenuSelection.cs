using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuSeletion : MonoBehaviour
{
    public GameObject guerreroPrefab;
    public GameObject raroPrefab;
    public GameObject fantasmaPrefab;

    public Vector3 spawnPosition = new Vector3(0, 0, 0);

    private GameObject personajeActual;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            seleccionarPersonaje(guerreroPrefab);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            seleccionarPersonaje(raroPrefab);
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            seleccionarPersonaje(fantasmaPrefab);
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Jugador jugador = personajeActual.GetComponent<Jugador>();
            if (jugador != null)
            {
                jugador.Atacar();
            }
        }
    }
    void seleccionarPersonaje(GameObject Prefab)
    {
        if (personajeActual == null)
        {
            Destroy(personajeActual);
        }
        personajeActual = Instantiate(Prefab, spawnPosition, Quaternion.identity);
        Debug.Log("Personaje " + personajeActual.name + " preciona Espacio para atacar");
    }
}