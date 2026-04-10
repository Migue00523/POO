using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Jugador : MonoBehaviour
{
    public string nombre;
    public int vida = 100;
    public int danio = 10;
    public SpriteRenderer spriteRender;

    public virtual void Atacar()
    {
        Debug.Log(nombre + "ataca con un danio de " + danio);
    }

    public void RecibirDanio(int cant)
    {
        vida -= cant;
        Debug.Log(nombre + "Recibe danio de " + cant + " Vida restante " + vida);
    }

    private void Start()
    {
        Debug.Log(nombre + " ha sido seleccionsdo");
    }
}