using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Raro : Jugador
{
    public Sprite spriteRaro;
    public override void Atacar()
    {
        Debug.Log(nombre + " dispara un espectro y hace " + danio + " puntos de daño");
        transform.localScale = Vector3.one * 1.1f;
    }

    private void Start()
    {
        nombre = "Raro";
        vida = 70;
        danio = 10;

        if (spriteRender != null && spriteRaro != null)
        {
            spriteRender.sprite = spriteRaro;
        }

    }
}
