using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]

public class SelectorEnemigo : MonoBehaviour
{

    [SerializeField]
    private Color colorSeleccionado = Color.cyan;
    [SerializeField]
    private Color colorNormal = Color.magenta;

    private SpriteRenderer sr;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public void MarcarComoSeleccionado(bool seleccionado)
    {
        if (sr == null) return;
        sr.color = seleccionado ? colorSeleccionado : colorNormal; //? Verdadero : Falso
    }
}

// Corutina es un metodo que se puede ejecutar y se pueden pausar el metodo, sin pausar el juego
