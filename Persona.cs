namespace API
{
    public class Persona
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public int DNI { get; set; }

        public Persona(string nombre, string apellido, int dni)
        {
            Nombre = nombre;
            Apellido = apellido;
            DNI = dni;
        }

        public virtual void MostrarDatos()
        {
            Console.WriteLine("nombre, apellido, dni" + Nombre, Apellido, DNI);
        }
    }

    public class Cliente : Persona
    {
        public int idCliente { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }

        public Cliente (string nombre, string apellido, int edad, int dni, int idCliente, string telefono, string email) : base (nombre, apellido, dni)
        {
            idCliente = idCliente;
            Email = email;
            Telefono = telefono;
        }
        public override void MostrarDatos()
        {
            Console.WriteLine(Email, Telefono, idCliente);
        }
    }

    public class Proveedor : Persona
    {
        public int idProveedor { get; set; }

        public Proveedor(int idProveedor, string nombre, string apellido, int dni) : base (nombre, apellido, dni)
        {
            this.idProveedor = idProveedor;
        }
    }

   
}

