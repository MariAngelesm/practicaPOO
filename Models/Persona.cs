namespace practicaPOO.Models;

//Crear una clase básica y un objeto de esa clase. 
public class Persona
{
    //Utilizar propiedades para acceder a los campos de una clase.
    public string Nombre { get; set; }
    public string Apellido { get; set; }
    public string Telefono { get; set; }
    public string Direccion { get; set; }
    public string Email { get; set; }
    public byte Edad { get; }
    public DateTime FechaNacimiento { get; set; }
    
   //Utilizar un constructor para inicializar un objeto. 
    public Persona(string nombre, string apellido, string telefono, string direccion, string email, byte edad, DateTime fechaNacimiento)
    {
        Nombre = nombre;
        Apellido = apellido;
        Telefono = telefono;
        Direccion = direccion;
        Email = email;
        Edad = edad;
        FechaNacimiento = fechaNacimiento;
    }
    
    //4) Crear y utilizar métodos dentro de una clase.
    public string ObtenerNombreCompleto()
    {
        return $"{Nombre} {Apellido}";
    }
    
    public
}




