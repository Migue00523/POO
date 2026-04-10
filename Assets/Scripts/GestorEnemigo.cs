using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GestorEnemigo : MonoBehaviour 
{
   [SerializeField] private GameObject gigantePrefab;
   [SerializeField] private GameObject dragonPrefab;
   [SerializeField] private GameObject bufonPrefab;

   //unidades de control para la creacion de enemigos
  [SerializeField] private float tiempoOleada = 5f; // Tiempo entre oleadas
  [SerializeField] private float tiempoEnemigos= 5f; //Tiempo de spawn de enemigos
  [SerializeField] private float cantidadOleada = 5; // cantidad e enemigos por oleada

    private List<Enemigo> enemigos = new List<Enemigo> ();

    private int enemigoActualIndex = 0;

    private Vector3[] spawnPoints = new Vector3[]
    {
        new Vector3 (-3, 0, 0),
        new Vector3 (-3, 2, 0),
        new Vector3 (0.5f, 3, 0),
        new Vector3 (2, 1, 0),
        new Vector3 (2, -1, 0),
    }; //Final de la lista

    //Puertas para obtener la informacion del enemigo actual y la lista con los enemigos

    public int EnemigoActualIndex => enemigoActualIndex; //Lo mismo a poner un get

    public List<Enemigo> Enemigos => enemigos;


    private void Start()
    {
        StartCoroutine(SpawnOleada()); //La corutina pide Numerator
    }

    private IEnumerator SpawnOleada()
    {
        GameObject[] prefabsNormal = { dragonPrefab, bufonPrefab };

        for(int i = 0; i<cantidadOleada; i ++)
        {
            int aleatorio = Random.Range(0, prefabsNormal.Length); // Lenght Valor del tamano de la lista

            Vector3 pos = spawnPoints[i % spawnPoints.Length]; // Asi se asegura que este dentro de los limites
        }
    }
}
