namespace RutasRazorEilincita.Models
{
    public class Empleado
    {
        public int Id { get; set; }           // campo clave / ID único
        public string Nombre { get; set; }
        public int Edad { get; set; }         // int porque necesitamos hacer cálculos
        public string Email { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }  // string aunque son números, porque puede llevar guiones
        public string Departamento { get; set; }
    }
}
