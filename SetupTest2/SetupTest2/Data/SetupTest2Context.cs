using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SetupTest2.Models;

namespace SetupTest2.Data
{
    public class SetupTest2Context : DbContext
    {
        public SetupTest2Context (DbContextOptions<SetupTest2Context> options)
            : base(options)
        {
        }

        public DbSet<SetupTest2.Models.Product> Product { get; set; } = default!;
    }
}
