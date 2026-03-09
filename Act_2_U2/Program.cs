using System;

public class Central_911
{
    private static Central_911 _instance;
    private static readonly object _lock = new object();

    public string Central { get; private set;  }

    private Central_911()
    {
        Central = "Central 911";
    }

    public static Central_911 Obtener_Instancia()
    {
        if (_instance == null)
        {
            lock (_lock)
            {
                if (_instance == null)
                {
                    _instance = new Central_911();
                }
            }
        }
        return _instance;
    }

    public void ConectarLlamada(Operador operador, string tipoEmergencia)
    {
        Console.WriteLine("\nLlamada conectada con el operador " + operador.Nombre);
        operador.AtiendeEmergencia(tipoEmergencia);
    }
}

public class Operador
{
    public int Id_Operador { get; set; }
    public string Nombre { get; set; }

    public Operador(int id, string nombre)
    {
        Id_Operador = id;
        Nombre = nombre;
    }

    public void AtiendeEmergencia(string tipoEmergencia)
    {
        Console.WriteLine($"Operador {Nombre} atendiendo emergencia de tipo: {tipoEmergencia}");

        switch (tipoEmergencia)
        {
            case "Intento de suicidio":
                Console.WriteLine("Enviando unidades de apoyo y rescate");
                break;
            case "Incendio":
                Console.WriteLine("Enviando bomberos");
                break;
            case "Accidente":
                Console.WriteLine("Enviando paramedicos y oficiales");
                break;
            case "Violeta":
                Console.WriteLine("Enviando una patrulla");
                break;
            case "Robo":
                Console.WriteLine("Enviando patrulla especializada");
                break;
            case "Bomba":
                Console.WriteLine("Enviando escuadron antibombas");
                break;
            case "Terremoto":
                Console.WriteLine("Enviando escuadron de rescate");
                break;
            case "Ataque Terrorista":
                Console.WriteLine("Enviando equipo anti-terrorista");
                break;
            case "Material Radiactivo":
                Console.WriteLine("Enviando escuadron de contingencia de materiales peligrosos");
                break;
            default:
                Console.WriteLine("Tipo de emergencia no reconocido");
                break;
        }
    }
}

internal class Program
{
    private static void Main(string[] args)
    {
        Central_911 Llamada1 = Central_911.Obtener_Instancia();
        Central_911 Llamada2 = Central_911.Obtener_Instancia();

        Operador op1 = new Operador(1, "Laura");
        Operador op2 = new Operador(2, "Carlos");
        Operador op3 = new Operador(2, "Luis");
        Operador op4 = new Operador(2, "Miguel");
        Operador op5 = new Operador(2, "Mark");

        Llamada1.ConectarLlamada(op1, "Incendio");
        Llamada1.ConectarLlamada(op1, "Accidente");

        Llamada1.ConectarLlamada(op2, "Violeta");
        Llamada1.ConectarLlamada(op2, "Intento de suicidio");

        Llamada1.ConectarLlamada(op3, "Robo");
        Llamada1.ConectarLlamada(op3, "Bomba");

        Llamada1.ConectarLlamada(op4, "Terremoto");
        Llamada1.ConectarLlamada(op4, "Material Radiactivo");

        Llamada1.ConectarLlamada(op5, "Ataque Terrorista");

        Console.WriteLine("\nReferenceEquals: " + ReferenceEquals(Llamada1, Llamada2));
        Console.ReadKey();


    }
}