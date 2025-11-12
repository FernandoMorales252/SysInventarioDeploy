using Microsoft.EntityFrameworkCore;
using SysInventarioDeploy.Models;
using System.Collections.Generic;

namespace SysInventarioDeploy.Data
{
  
        public class InventarioContext : DbContext
        {
            public InventarioContext(DbContextOptions<InventarioContext> options) : base(options)
            {
            }

            public DbSet<Producto> Producto { get; set;}
            public DbSet<ClienteLFMP> ClienteLFMP { get; set; }

    }
}
