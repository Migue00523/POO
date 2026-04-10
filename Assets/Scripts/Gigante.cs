using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.Video;

public class Gigante : Enemigo, IInteractivo, IGuardar
{
    public Gigante(string nombre, int vida, int danio) : base(nombre, vida, danio) { }

    private void Awake()// Awake pero del renderizado 
    {
        nombre = "Gigante";
        vida = 150;
        danio = 15;

    }
    // Sobre escribir el metodo

    public override void Atacar()
    {
        Debug.Log("Mazasoooooo");
       // transform.localScale = Vector3.one * 2f; // mover entre los ejes (0,0,0) *2f - (0,1,0)
    }

    public override void Morir()
    {
        Debug.Log($" {nombre} dijo:  AAAAAAAAAAAAAAAAAAAAHHHHHHHH");
        //transforn.localScale = Vector3.zero;

    }

    void IInteractivo.Interactuar()
    {
        Debug.Log("Para pasar");
    }

    public void Guardar()
    {
        Debug.Log("Guarda el maso");
    }

    public void Cargar() 
    {
        Debug.Log("Carga el maso");
    }


}