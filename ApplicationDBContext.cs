

// using keyword is used to import namespace

using CrudOperation.Models;
using Microsoft.EntityFrameworkCore;

namespace CrudOperation
{

    //inheritance

    // why we use applicationdbcontext

    // Applicationdbcontext is the main class that connects our application to the database
    public class ApplicationDBContext: DbContext
    {
        public ApplicationDBContext(DbContextOptions options) : base(options)
        {
        }

        //What is DbSet

        //DbSet reprents a table in the database
        public DbSet<Student>  Students { get; set; }

        public DbSet<Product> ProductAdd { get; set; }


       
    }
}
