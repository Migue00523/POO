using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fantasma : Jugador
{
    public Sprite spriteFantasma;

    public override void Atacar()
    {
        Debug.Log(nombre + " dispara un espectro y hace " + danio + " puntos de daño");
        transform.localScale = Vector3.one * 1.1f;
    }

    private void Start()
    {
        nombre = "Fantasma";
        danio = 25;

        if (spriteRender != null && spriteFantasma != null)
        {
            spriteRender.sprite = spriteFantasma;
        }

    }
}