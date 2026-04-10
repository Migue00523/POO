using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bufon : Enemigo, IInteractivo, IGuardar
{
    public Bufon() : base("Bufon", 35, 10) { }

    public override void Atacar()
    {
        Debug.Log($"Alejate que hacesssssssss");
    }
    public void Curarse()
    {
        Debug.Log("Comer");
        Vida += 5;
    }

    void IInteractivo.Interactuar()
    { 
        Debug.Log("Alejate");
    }

    public void Cargar()
    {
        Debug.Log("Cargar objetos");
    }
    public void Guardar()
    {
        Debug.Log("Bufon a Robado");
    }


}
