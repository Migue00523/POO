using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IDanio

{
    int Vida { get; set; } //Preguntar por una vida o asignar el valor  
    void RecibirDanio(int danio);

}
// Todo esto es una interfaz
