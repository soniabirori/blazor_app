using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BlazorApp4CRUD.Models;

namespace BlazorApp4CRUD.Data
{
    public class BlazorApp4CRUDContext : DbContext
    {
        public BlazorApp4CRUDContext (DbContextOptions<BlazorApp4CRUDContext> options)
            : base(options)
        {
        }

        public DbSet<BlazorApp4CRUD.Models.Book> Book { get; set; } = default!;
    }
}
