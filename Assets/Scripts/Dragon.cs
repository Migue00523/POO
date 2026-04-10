using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dragon : Enemigo, IInteractivo
{
    public Dragon() : base("Muerte Roja", 60, 60)// Nombre / vida / Daño
    {

    }

    public void Interactuar()
    {
        Debug.Log("Rarwwwwwww");
    }

    public override void Atacar()
    {
        Debug.Log($"{nombre} atacar con Llamarada");
    }
}