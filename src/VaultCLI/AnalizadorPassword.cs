using System;
using System.Security.Cryptography;
using System.Text;

namespace VaultCLI
{
    public static class AnalizadorPassword
    {
        private const string MAYUSCULAS = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private const string MINUSCULAS = "abcdefghijklmnopqrstuvwxyz";
        private const string NUMEROS = "0123456789";
        private const string SIMBOLOS = "!@#$%^&*()_+-=[]{}|;:,.<>?";

        private const int LONGITUD_MINIMA = 8;

        public static Fortaleza CalcularFortaleza(string password)
        {
            if (string.IsNullOrEmpty(password))
                return Fortaleza.Debil;

            int puntaje = 0;

            // Evaluar longitud (máximo 4 puntos)
            if (password.Length >= 8) puntaje += 1;
            if (password.Length >= 12) puntaje += 1;
            if (password.Length >= 16) puntaje += 1;
            if (password.Length >= 20) puntaje += 1;

            // Evaluar variedad de caracteres (máximo 3 puntos)
            bool tieneMayuscula = false, tieneMinuscula = false, tieneNumero = false, tieneSimbolo = false;

            // Uso de bucle foreach para recorrer cada carácter
            foreach (char c in password)
            {
                if (char.IsUpper(c)) tieneMayuscula = true;
                else if (char.IsLower(c)) tieneMinuscula = true;
                else if (char.IsDigit(c)) tieneNumero = true;
                else if (char.IsSymbol(c) || char.IsPunctuation(c)) tieneSimbolo = true;
            }

            if (tieneMayuscula) puntaje += 1;
            if (tieneMinuscula) puntaje += 1;
            if (tieneNumero) puntaje += 1;
            if (tieneSimbolo) puntaje += 1;

            // Clasificar segun el puntaje obtenido
            if (puntaje <= 3) return Fortaleza.Debil;
            else if (puntaje <= 5) return Fortaleza.Media;
            else return Fortaleza.Fuerte;
        }


        public static int CalcularEntropia(string password)
        {
            if (string.IsNullOrEmpty(password))
                return 0;

            // Determinar el tamaño del conjunto de caracteres utilizado
            int conjuntoCaracteres = 0;
            bool tieneMayuscula = false, tieneMinuscula = false, tieneNumero = false, tieneSimbolo = false;

            foreach (char c in password)
            {
                if (char.IsUpper(c)) tieneMayuscula = true;
                else if (char.IsLower(c)) tieneMinuscula = true;
                else if (char.IsDigit(c)) tieneNumero = true;
                else if (char.IsSymbol(c) || char.IsPunctuation(c)) tieneSimbolo = true;
            }

            if (tieneMayuscula) conjuntoCaracteres += 26;
            if (tieneMinuscula) conjuntoCaracteres += 26;
            if (tieneNumero) conjuntoCaracteres += 10;
            if (tieneSimbolo) conjuntoCaracteres += 33; // Aproximado

            // Si no hay variedad, usar al menos 26 (solo minusculas)
            if (conjuntoCaracteres == 0) conjuntoCaracteres = 26;

            double entropia = password.Length * Math.Log2(conjuntoCaracteres);
            return (int)Math.Round(entropia);
        }

        public static bool EsSegura(string password)
        {
            return CumplePolitica(password, LONGITUD_MINIMA, false, false, true, true);
        }

        private static bool CumplePolitica(string password, int minLongitud,
            bool reqMayuscula, bool reqMinuscula, bool reqNumero, bool reqSimbolo)
        {
            if (string.IsNullOrEmpty(password) || password.Length < minLongitud)
                return false;

            bool tieneMayuscula = false, tieneMinuscula = false, tieneNumero = false, tieneSimbolo = false;

            foreach (char c in password)
            {
                if (char.IsUpper(c)) tieneMayuscula = true;
                else if (char.IsLower(c)) tieneMinuscula = true;
                else if (char.IsDigit(c)) tieneNumero = true;
                else if (char.IsSymbol(c) || char.IsPunctuation(c)) tieneSimbolo = true;
            }

            return (!reqMayuscula || tieneMayuscula)
                && (!reqMinuscula || tieneMinuscula)
                && (!reqNumero || tieneNumero)
                && (!reqSimbolo || tieneSimbolo);
        }

        public static string GenerarContrasenaSegura(int longitud = 16)
        {
            // Asegurar longitud mínima (la misma constante que usa EsSegura)
            if (longitud < LONGITUD_MINIMA) longitud = LONGITUD_MINIMA;

            // Construir la contraseña asegurando al menos un carácter de cada tipo
            StringBuilder password = new StringBuilder();

            // Asegurar al menos una mayúscula, minúscula, número y símbolo
            password.Append(ElegirCaracter(MAYUSCULAS));
            password.Append(ElegirCaracter(MINUSCULAS));
            password.Append(ElegirCaracter(NUMEROS));
            password.Append(ElegirCaracter(SIMBOLOS));

            // Completar el resto de la longitud con caracteres aleatorios
            string todosLosCaracteres = MAYUSCULAS + MINUSCULAS + NUMEROS + SIMBOLOS;
            for (int i = 4; i < longitud; i++)
            {
                password.Append(ElegirCaracter(todosLosCaracteres));
            }

            // Mezclar los caracteres para que no siempre empiecen con el mismo patrón
            string resultado = MezclarString(password.ToString());

            if (!CumplePolitica(resultado, longitud, true, true, true, true) || !EsSegura(resultado))
                throw new InvalidOperationException(
                    "La contraseña generada no cumple la política. Revisa los conjuntos de caracteres.");

            return resultado;
        }

        // Elige un carácter uniformemente al azar de un conjunto.
        private static char ElegirCaracter(string conjunto)
        {
            return conjunto[IndiceAleatorio(conjunto.Length)];
        }
        private static int IndiceAleatorio(int n)
        {
            return RandomNumberGenerator.GetInt32(n);
        }


        private static string MezclarString(string input)
        {
            char[] arreglo = input.ToCharArray();

            // Algoritmo Fisher-Yates para mezclar.
            for (int i = arreglo.Length - 1; i > 0; i--)
            {
                int j = IndiceAleatorio(i + 1);
                char temp = arreglo[i];
                arreglo[i] = arreglo[j];
                arreglo[j] = temp;
            }

            return new string(arreglo);
        }
    }
}
