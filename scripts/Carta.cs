using Godot;
using System;
using System.Collections.Generic;

public partial class Carta : Control
{
	[Export]
	public string nombre = "placeholder";
	public List<Dado> dados;
	[Export]
	public int coste = 0;
	[Export]
	public Texture2D sprite = null;

	//referencias nodos
	public Sprite2D nodoSprite2D;
	public Label labelNombre;
	public Label labelCoste;
	public BoxContainer descripcion;
	public Area2D area2D;
	public Node dadosNodo;
	//referencias nodos

	//flags
	public bool seleccionado = false;
	public bool mouseSobreCarta = false;
	//flags

	public override void _Ready()
	{
		//referencias nodos
		nodoSprite2D = GetNode<Sprite2D>("Sprite2D");
		labelNombre = GetNode<Label>("Labels/LabelNombre");
		labelCoste = GetNode<Label>("Labels/LabelCoste");
		descripcion = GetNode<BoxContainer>("Descripcion");
		area2D = GetNode<Area2D>("Area2D");
		dadosNodo = GetNode<Node>("Dados");
		//referencias nodos

		//asignar sprite a nodo Texture2D
		if (sprite == null)
		{
			sprite = GD.Load<Texture2D>("res://icon.svg");
		}
		else
		{
			nodoSprite2D.Texture = sprite;
		}
		//asignar sprite a nodo Texture2D

		//asignar string a labels
		labelNombre.Text = nombre;
		labelCoste.Text = coste.ToString();
		//asignar string a labels

		//obtener dados
		dados = new List<Dado>();
		foreach (Node hijo in dadosNodo.GetChildren())
		{
			if (hijo is Dado dado)
			{
				dados.Add(dado);
			}
		}
		//obtener dados

		//asignar eventos
		area2D.MouseEntered += MouseEntroCarta;
		area2D.MouseExited += MouseSalioCarta;
		//asignar eventos

		//asignar dados a descripcion
		foreach(Dado dado in dados)
		{
			Label labelAñadir = new Label();
			labelAñadir.Text = dado.tipoDeDado.ToString() + " " + dado.cantidadMinima.ToString() + "~" + dado.cantidadMaxima;
			labelAñadir.HorizontalAlignment = HorizontalAlignment.Center;
			labelAñadir.AutowrapMode = TextServer.AutowrapMode.Word;
			descripcion.AddChild(labelAñadir);
        }
		//asignar dados a descripcion
	}

	public override void _Process(double delta)
    {

    }

	public void MouseEntroCarta()
	{
		mouseSobreCarta = true;

		descripcion.Visible = true;
		GD.Print("Hola mundo");
	}
	public void MouseSalioCarta()
    {
		mouseSobreCarta = false;

		descripcion.Visible = false;
		GD.Print("Hola mundo");
    }
}
