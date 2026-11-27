using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace VaultCLI
{

    public class GestorVault
    {
        // Lista privada para almacenar todas las cuentas
        private List<Cuenta> cuentas;
        // SHA-256 (UTF-8) de la master password de demostración:
        //   3eb3fe66b31e3b4d10fa70b5cad49c7112294af6ae4e476a1c405155d45aa121
        // Para cambiar la clave, calcula el hash de la nueva y reemplaza los bytes:
        //   PowerShell: [BitConverter]::ToString([Security.Cryptography.SHA256]::Create().ComputeHash([Text.Encoding]::UTF8.GetBytes("NuevaClave")))
        //   Linux/macOS: printf '%s' 'NuevaClave' | sha256sum
        //
        // NOTA PARA v2 (fuera de alcance): SHA-256 directo es DEMASIADO RÁPIDO y no lleva sal.
        // Si alguien obtiene este hash, puede probar miles de millones de claves por segundo
        // o usar tablas precomputadas. En producción se debe usar un KDF lento con sal aleatoria:
        // PBKDF2 (Rfc2898DeriveBytes con muchas iteraciones) o, mejor, Argon2id, y guardar
        // sal + hash en un archivo/configuración protegida, no en el código fuente.
        private static readonly byte[] HASH_MASTER = new byte[]
        {
            0x3E, 0xB3, 0xFE, 0x66, 0xB3, 0x1E, 0x3B, 0x4D,
            0x10, 0xFA, 0x70, 0xB5, 0xCA, 0xD4, 0x9C, 0x71,
            0x12, 0x29, 0x4A, 0xF6, 0xAE, 0x4E, 0x47, 0x6A,
            0x1C, 0x40, 0x51, 0x55, 0xD4, 0x5A, 0xA1, 0x21
        };

        public GestorVault()
        {
            cuentas = new List<Cuenta>();
        }

        public bool Autenticar()
        {
            int intentos = 0;
            const int MAX_INTENTOS = 3;

            do
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("Introduce la Password: ");
                Console.ResetColor();
                string entrada = Console.ReadLine();

                if (VerificarMasterPassword(entrada))
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("## Autenticacion Existosa!!");
                    Console.ResetColor();
                    Console.ReadKey();
                    return true;
                }
                else
                {
                    intentos++;
                    int intentosRestantes = MAX_INTENTOS - intentos;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"X La Password es incorrecta, solo te quedan: {intentosRestantes} intentos");
                    Console.ResetColor();

                    if (intentosRestantes > 0)
                    {
                        Console.WriteLine("Presiona cualquier tecla para intentarlo de nuevo...");
                        Console.ReadKey();
                    }
                }
            } while (intentos < MAX_INTENTOS);

            return false;
        }

        private static bool VerificarMasterPassword(string entrada)
        {
            byte[] bytesEntrada = Encoding.UTF8.GetBytes(entrada ?? string.Empty);

            byte[] hashEntrada;
            using (SHA256 sha = SHA256.Create())
            {
                hashEntrada = sha.ComputeHash(bytesEntrada);
            }

            return CryptographicOperations.FixedTimeEquals(hashEntrada, HASH_MASTER);
        }

        public void AgregarCuenta(Cuenta cuenta)
        {
            if (cuenta != null)
            {
                cuentas.Add(cuenta);
            }
        }

        public bool ExisteServicio(string servicio)
        {
            if (string.IsNullOrWhiteSpace(servicio))
                return false;


            return cuentas.Any(c => c.Servicio.Equals(servicio, StringComparison.OrdinalIgnoreCase));
        }
        public List<Cuenta> ObtenerTodasLasCuentas()
        {
            return new List<Cuenta>(cuentas);
        }

        public Cuenta BuscarPorServicio(string servicio)
        {
            if (string.IsNullOrWhiteSpace(servicio))
                return null;

            foreach (var cuenta in cuentas)
            {
                if (cuenta.Servicio.Equals(servicio, StringComparison.OrdinalIgnoreCase))
                {
                    return cuenta;
                }
            }
            return null;
        }
        public bool EliminarCuenta(string servicio)
        {
            if (string.IsNullOrWhiteSpace(servicio))
                return false;

            Cuenta cuentaAEliminar = BuscarPorServicio(servicio);
            if (cuentaAEliminar != null)
            {
                return cuentas.Remove(cuentaAEliminar);
            }
            return false;
        }

        public int ContarCuentas()
        {
            return cuentas.Count;
        }
        public void LimpiarCuentas()
        {
            cuentas.Clear();
        }
    }
}
