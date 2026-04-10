using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Enemigo : MonoBehaviour, IDanio //Abstracta que no se instancie, que no se cree un objeto
{
    protected string nombre;
    protected int vida;
    protected int danio;

    public Enemigo(string nombre, int vida, int danio)
    {
        this.nombre = nombre;
        this.Vida = vida;
        this.danio = danio;
    }

    public int Vida
    {
        get => vida;
        set => vida = Mathf.Clamp(value, 0, 100); //Asegurarse para que el dato no sea negativo, ni supere el limite:/ Valor que va a llegar /Dato minimo / Dato maximo

    }

    public void RecibirDanio(int danio)
    {
        if (danio > 0)
        {
            Vida -= danio;
            Debug.Log("Daño recibido a: " + nombre + " La cantidad: " + danio);

            if (vida <= 0)
            {
                Morir();
            }
        }

    }

    public abstract void Atacar();

    public virtual void Morir()
    {
        Debug.Log($"{nombre} ha sido derrotado");
        // GameObject.SetActive(false);
    }
}