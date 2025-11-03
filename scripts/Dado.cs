using Godot;
using System;

public partial class Dado : Node
{
    public enum TipoDeDado
    {
        Velocidad = 0,
        Corte = 1,
        Penetrante = 2,
        Contundente = 3,
        Defensa = 4,
        Esquiva = 5
    }

    [Export]
    public int cantidadMinima = 0;
    [Export]
    public int cantidadMaxima = 1;
    [Export]
    public TipoDeDado tipoDeDado = TipoDeDado.Velocidad;

    public int LanzarDados()
    {
        return GD.RandRange(cantidadMinima, cantidadMaxima);
    }
    

}
