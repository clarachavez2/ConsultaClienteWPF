using System.Collections.Generic;
using System.Data.Entity;
using System.Runtime.Remoting.Contexts;

namespace ConsultaClienteWPF.Models
{
    public class ClienteContext : DbContext
    {
        public ClienteContext() : base("name=EscuelaDBConnection")
        {
        }
        public DbSet<Alumno> Alumnos { get; set; }
    }
}
