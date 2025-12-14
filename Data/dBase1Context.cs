using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using dBase1.Models;

namespace dBase1.Data
{
    public class dBase1Context : DbContext
    {
        public dBase1Context (DbContextOptions<dBase1Context> options)
            : base(options)
        {
        }

        public DbSet<dBase1.Models.StaffMember> StaffMember { get; set; } = default!;
    }
}
