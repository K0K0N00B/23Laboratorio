namespace _21;

public class PizzeriaLoca
{
    public string[] menuIngredientes = { "Peperoni", "Piña", "Jamon", "Champiñones" };


    public void OrderPizza()
    {
        Console.WriteLine("Orden recibida: Pizza sencilla de queso.");
    }


    public void OrderPizza(string[] misIngredientes)
    {
        Console.WriteLine("Orden recibida con ingredientes especiales:");
        
        foreach (string ing in misIngredientes)
        {
            bool encontrado = false;
            foreach (string menu in menuIngredientes)
            {
                if (ing == menu)
                {
                    encontrado = true;
                    break;
                }
            }

            if (encontrado)
            {
                Console.WriteLine("- " + ing);
            }
            else
            {
                Console.WriteLine("- Lo sentimos, no tenemos: " + ing);
            }
        }
    }


    public void OrderPizza(bool extraQueso)
    {
        if (extraQueso)
        {
            Console.WriteLine("Orden recibida: Pizza sencilla con EXTRA QUESO.");
        }
        else
        {
            Console.WriteLine("Orden recibida: Pizza sencilla normal.");
        }
    }
}