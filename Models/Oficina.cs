namespace RutasRazorEilincita.Models
{
    public class Oficina
    {
        public int Id { get; set; }           // Clave primaria (Entity Framework la detecta automáticamente)
        public string Ubicacion { get; set; }
        public int CantidadEmpleados { get; set; }
        public bool AtencionClientes { get; set; }
    }
}
