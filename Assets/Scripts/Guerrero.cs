using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Guerrero : Jugador
{
    public Sprite spriteGuerrero;
    public override void Atacar()
    {
        Debug.Log(nombre + " dispara un espectro y hace " + danio + " puntos de danio");
        transform.localScale = Vector3.one * 1.1f;
    }

    private void Start()
    {
        nombre = "Guerrero";
        danio = 40;

        if (spriteRender != null && spriteGuerrero != null)
        {
            spriteRender.sprite = spriteGuerrero;
        }

    }
}