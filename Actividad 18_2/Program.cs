
using System;

class Estudiante
{
    private string nombre;
    private int edad;
    private double nota;

    public string Nombre
    {
        get { return nombre; } 
        set
        {
            if (value.Length > 3)
            {
                nombre = value;
            }
            else
            {
                Console.WriteLine("El nombre debe tener mas de 3 caracteres");
            }
        }
    }
public int Edad
    {
        get { return edad; }
        set
        {
            if (value > 0)
            {
                edad = value;
            }
            else
            {
                Console.WriteLine("El ingreso de la edad debe ser mayor a Cero");
            }
        }
    }
    public double Nota
    {
        get { return nota; }
        set
        {
            if (value >= 0 && value <= 100)
            {
                nota = value;
            }
            else
            {
                Console.WriteLine("La nota ingresada debe estar entre 0 Y 100");
            }
        }
    }
    public string Estado()
    {
        if (nota >= 61)
        {
            return "Aprobado";
        }
        else
        {
            return "Reprobado";
        }
    }
}
