using Microsoft.EntityFrameworkCore;

namespace Ec.Edu.Monster.Models;

public partial class SIGHContext
{
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        // Se compara la descripción original al editar o eliminar, sin alterar el esquema SQL.
        modelBuilder.Entity<PedepDepar>()
            .Property(departamento => departamento.PedepDescri)
            .IsConcurrencyToken();
    }
}
