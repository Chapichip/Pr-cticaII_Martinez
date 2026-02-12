namespace PrácticaII_Martinez
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int cantidadPersonas = 0, edadPersona;
            string nombrePersona;

            while (true)
            {
                Console.Write("Ingresa la cantidad de personas a clasificar como minímo 1: ");
                if (int.TryParse(Console.ReadLine(), out cantidadPersonas) && cantidadPersonas >= 1)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Cantidad inválida. Debe ser un número mayor o igual a 1.");
                }
            }
            if (cantidadPersonas == 1)
            {
                Console.Write("Ingresa el nombre de la persona: ");
                nombrePersona = Console.ReadLine() ??"";

                while (true)
                {
                    Console.Write("Ingresa la edad de la persona: ");
                    if (int.TryParse(Console.ReadLine(), out edadPersona) && edadPersona >= 0)
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Edad inválida. Ingresa un número válido.");
                    }
                }


                Console.WriteLine("");
                Console.WriteLine("--Lista General--");
                Console.WriteLine(nombrePersona + " - " + edadPersona);

                if (edadPersona >= 18)
                {
                    Console.WriteLine(nombrePersona + " Es mayor de edad");
                }
                else
                {
                    Console.WriteLine(nombrePersona + " Es menor de edad");
                }
            }
            else
            {
                List<string> nombresPersonas = new List<string>();
                List<int> edadesPersonas = new List<int>();

                List<string> nombresPersonasMayores = new List<string>();
                List<int> edadesPersonasMayores = new List<int>();

                List<string> nombresPersonasMenores = new List<string>();
                List<int> edadesPersonasMenores = new List<int>();

                for (int i = 1; i <= cantidadPersonas; i++)
                {
                    Console.Write("Ingresa el nombre de la persona " + i + ": ");
                    nombrePersona = Console.ReadLine()??"";

                    while (true)
                    {
                        Console.Write("Ingresa la edad de la persona " + i + ": ");
                        if (int.TryParse(Console.ReadLine(), out edadPersona) && edadPersona >= 0)
                        {
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Edad inválida. Ingresa un número válido.");
                        }
                    }

                    nombresPersonas.Add(nombrePersona);
                    edadesPersonas.Add(edadPersona);

                    if (edadPersona >= 18)
                    {
                        nombresPersonasMayores.Add(nombrePersona);
                        edadesPersonasMayores.Add(edadPersona);
                    }
                    else
                    {
                        nombresPersonasMenores.Add(nombrePersona);
                        edadesPersonasMenores.Add(edadPersona);
                    }
                }
                Console.WriteLine("");
                Console.WriteLine("--Lista General--");
                Console.WriteLine("");

                for (int i = 0; i < nombresPersonas.Count; i++)
                {
                    Console.WriteLine(nombresPersonas[i] + " - " + edadesPersonas[i]);
                }

                if (nombresPersonasMayores.Count > 0)
                {
                    Console.WriteLine("");
                    Console.WriteLine("--Personas Mayores--");
                    Console.WriteLine("");

                    for (int i = 0; i < nombresPersonasMayores.Count; i++)
                    {
                        Console.WriteLine(nombresPersonasMayores[i] + " - " + edadesPersonasMayores[i]);
                    }
                }
                if (nombresPersonasMenores.Count > 0)
                {
                    Console.WriteLine("");
                    Console.WriteLine("--Personas Menores--");
                    Console.WriteLine("");

                    for (int i = 0; i < nombresPersonasMenores.Count; i++)
                    {
                        Console.WriteLine(nombresPersonasMenores[i] + " - " + edadesPersonasMenores[i]);
                    }
                }
            }
        }
    }
}
                 