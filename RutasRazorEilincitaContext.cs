using Microsoft.EntityFrameworkCore;

public class RutasRazorEilincitaContext(DbContextOptions<RutasRazorEilincitaContext> options) : DbContext(options)
{
    public DbSet<RutasRazorEilincita.Models.Empleado> Empleado { get; set; } = default!;
    public DbSet<RutasRazorEilincita.Models.Cliente> Cliente { get; set; } = default!;
    public DbSet<RutasRazorEilincita.Models.Oficina> Oficina { get; set; } = default!;
}
