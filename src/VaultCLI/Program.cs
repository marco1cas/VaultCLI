using System;
using System.Linq;

namespace VaultCLI
{

    class Program
    {
        // GestorVault se instancia porque MANTIENE ESTADO (lista de cuentas)
        private static GestorVault gestor = new GestorVault();

        static void Main()
        {
            Console.Title = "Vault CLI - Gestor de Contraseñas";

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            string asciiArt = @"
#    #   ##   #    # #    ######          ####  #      ###
#    #  #  #  #    # #      ##           #    # #       #
 #  #  #    # #    # #      ##   ######  #      #       #
 #  #  ###### #    # #      ##           #      #       #
  ##   #    # #    # #      ##           #    # #       #
  ##   #    #  ####  ###### ##            ####  ###### ###
";
            Console.WriteLine(asciiArt);
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("WELCOME TO VAULT-CLI");
            Console.ResetColor();
            Console.WriteLine();
            // Autenticacion Inicial
            if (!gestor.Autenticar())
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("## Demasiados intentos fallidos, El sistema se Detendra...");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            bool salir = false;
            do
            {
                Console.Clear();
                MostrarMenu();
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        RegistrarCuenta();
                        break;
                    case "2":
                        GenerarContrasena();
                        break;
                    case "3":
                        EvaluarSeguridad();
                        break;
                    case "4":
                        ListarCuentas();
                        break;
                    case "5":
                        salir = true;
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Cerrando Vault-CLI...");
                        Console.ResetColor();
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("X Opcion invalida, solo ingresa las opciones ya vistas=  ");
                        Console.ResetColor();
                        EsperarTecla();
                        break;
                }
            } while (!salir);
        }

        private static void MostrarMenu()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("=========================================");
            Console.WriteLine("|            MENÚ PRINCIPAL             |");
            Console.WriteLine("=========================================");
            Console.WriteLine("|  1. Registrar una cuenta/servicio     |");
            Console.WriteLine("|  2. Generar una contraseña            |");
            Console.WriteLine("|  3. Evaluar seguridad de contraseña   |");
            Console.WriteLine("|  4. Listar cuentas guardadas          |");
            Console.WriteLine("|  5. Salir del sistema                 |");
            Console.WriteLine("=========================================");
            Console.ResetColor();
            Console.Write("==> Seleccione una opción: ");
        }

        private static void RegistrarCuenta()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("## REGISTRO DE NUEVA CUENTA ##");
            Console.ResetColor();

            string servicio = "";
            bool servicioValido = false;
            do
            {
                Console.Write("## Servicio (ej. Gmail, Facebook): ");
                servicio = Console.ReadLine().Trim();

                if (string.IsNullOrWhiteSpace(servicio))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("X EL servicio no puede estar vacio");
                    Console.ResetColor();
                }
                else if (gestor.ExisteServicio(servicio))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"X El nombre: '{servicio}' esta en uso,utiliza otro nombre...");
                    Console.ResetColor();
                    servicio = "";
                }
                else
                {
                    servicioValido = true;
                }
            } while (!servicioValido);

            Console.Write("## Usuario: ");
            string usuario = Console.ReadLine().Trim();
            if (string.IsNullOrWhiteSpace(usuario))
            {
                usuario = "Sin especificar";
            }

            string password = "";
            bool passwordValida = false;
            do
            {
                Console.Write("## Contraseña (minimo 8 caracteres, incluir numeros y simbolos): ");
                password = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(password))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("X La contraseña no puede estar vacia");
                    Console.ResetColor();
                    continue;
                }

                // Validar seguridad de la contraseña
                if (!AnalizadorPassword.EsSegura(password))
                {
                    string simbolos = "!@#$%^&*()";
                    bool tieneLongitud = password.Length >= 8;
                    bool tieneNumero = password.Any(char.IsDigit);
                    bool tieneSimbolo = password.Any(c => simbolos.Contains(c));

                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("X Contraseña es debil y le Falta:");
                    if (!tieneLongitud)
                        Console.WriteLine("   - Al menos 8 caracteres");
                    if (!tieneNumero)
                        Console.WriteLine("   - Al menos 1 número");
                    if (!tieneSimbolo)
                        Console.WriteLine("   - Al menos 1 símbolo (!@#$%^&*(), etc.)");
                    Console.ResetColor();
                }
                else
                {
                    passwordValida = true;
                }

            } while (!passwordValida);

            // Instancias de Cuenta para crear y guardar la cuenta
            Cuenta nuevaCuenta = new Cuenta(servicio, usuario, password);
            gestor.AgregarCuenta(nuevaCuenta);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"## Cuenta '{servicio}' registrada exitosamente.");
            Console.ResetColor();
            EsperarTecla();
        }

        private static void GenerarContrasena()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("## GENERADOR DE CONTRASEÑA SEGURA");
            Console.ResetColor();
            // Solicitar longitud con validacion
            int longitud = 16; // Valor por defecto
            Console.Write("## Longitud deseada (mínimo 8, máximo 50) [16]: ");
            string entradaLongitud = Console.ReadLine();

            // Si el usuario presiona Enter sin escribir, usa el valor por defecto
            if (!string.IsNullOrWhiteSpace(entradaLongitud))
            {
                if (!int.TryParse(entradaLongitud, out longitud) || longitud < 8 || longitud > 50)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("## Longitud invalida. Usando longitud predeterminada: 16");
                    longitud = 16;
                    Console.ResetColor();
                }
            }

            // Generar contraseña
            string nuevaPassword = AnalizadorPassword.GenerarContrasenaSegura(longitud);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"## Contraseña generada: {nuevaPassword}");
            Console.ResetColor();
            Console.WriteLine($"## Longitud: {nuevaPassword.Length} caracteres");
            Console.WriteLine($"## Nivel de seguridad: {TextoFortaleza(AnalizadorPassword.CalcularFortaleza(nuevaPassword))}");
            EsperarTecla();
        }

        private static void EvaluarSeguridad()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("ANALIZADOR DE SEGURIDAD DE CONTRASEÑA");
            Console.ResetColor();
            Console.WriteLine("-----------------------------------------");

            Console.Write("## Ingrese la contraseña a evaluar: ");
            string password = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(password))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("X No ingresaste ninguna contraseña");
                Console.ResetColor();
                EsperarTecla();
                return;
            }

            // Evaluar fortaleza - Abastraccion
            Fortaleza fortaleza = AnalizadorPassword.CalcularFortaleza(password);
            int entropia = AnalizadorPassword.CalcularEntropia(password);

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n## RESULTADOS DEL ANALISIS:");
            Console.ResetColor();
            Console.WriteLine($"## Contraseña: {password}");
            Console.WriteLine($"## Longitud: {password.Length} caracteres");

            // Mostrar fortaleza con color
            Console.Write("## Fortaleza: ");
            switch (fortaleza)
            {
                case Fortaleza.Debil:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
                case Fortaleza.Media:
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    break;
                case Fortaleza.Fuerte:
                    Console.ForegroundColor = ConsoleColor.Green;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Gray;
                    break;
            }
            Console.WriteLine(TextoFortaleza(fortaleza));
            Console.ResetColor();

            Console.WriteLine($"## Entropia aproximada: {entropia} bits");

            // Recomendaciones si es débil
            if (fortaleza == Fortaleza.Debil)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("## Recomendacion: Use al menos 8 caracteres con mayusculas, minusculas, numeros y simbolos.");
                Console.ResetColor();
            }
            else if (fortaleza == Fortaleza.Media)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("## Sugerencia: Agregue mas simbolos o aumente la longitud para mayor seguridad.");
                Console.ResetColor();
            }

            EsperarTecla();
        }

        private static void ListarCuentas()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("LISTA DE CUENTAS GUARDADAS");
            Console.ResetColor();
            Console.WriteLine("-----------------------------------------");

            var cuentas = gestor.ObtenerTodasLasCuentas();

            // Uso de estructura de control if-else
            if (cuentas.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("## No hay cuentas registradas en el sistema.");
                Console.ResetColor();
            }
            else
            {
                // Uso de bucle foreach para recorrer la lista
                int contador = 1;
                foreach (var cuenta in cuentas)
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.WriteLine($"[{contador}] {cuenta.Servicio}");
                    Console.ResetColor();
                    Console.WriteLine($"## Usuario: {cuenta.Usuario}");
                    Console.WriteLine($"## Contraseña: {cuenta.Password}");
                    Console.WriteLine($"## Seguridad: {TextoFortaleza(AnalizadorPassword.CalcularFortaleza(cuenta.Password))}");
                    Console.WriteLine("   -----------------------------------------");
                    contador++;
                }
            }

            EsperarTecla();
        }

        private static string TextoFortaleza(Fortaleza fortaleza)
        {
            switch (fortaleza)
            {
                case Fortaleza.Debil: return "Debil";
                case Fortaleza.Media: return "Media";
                case Fortaleza.Fuerte: return "Fuerte";
                default: return fortaleza.ToString();
            }
        }

        private static void EsperarTecla()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("\nPresione cualquier tecla para continuar...");
            Console.ResetColor();
            Console.ReadKey();
        }
    }
}
