namespace VaultCLI
{

    public class Cuenta
    {
        // Atributos privados (encapsulamiento)
        private string servicio;
        private string usuario;
        private string password;

        public Cuenta(string servicio, string usuario, string password)
        {
            this.servicio = servicio;
            this.usuario = usuario;
            this.password = password;
        }

        public string Servicio
        {
            get { return servicio; }
            set { servicio = value; }
        }

        public string Usuario
        {
            get { return usuario; }
            set { usuario = value; }
        }

        public string Password
        {
            get { return password; }
            set { password = value; }
        }

        // Polimorfismo
        public override string ToString()
        {
            return $"Servicio: {servicio}, Usuario: {usuario}, Contraseña: {password}";
        }
    }
}
