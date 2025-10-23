using Microsoft.EntityFrameworkCore;

namespace isgasoir
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure Chapitre-Activite relationship
            modelBuilder.Entity<Activite>()
                .HasOne(a => a.Chapitre)
                .WithMany(c => c.Activities!)
                .HasForeignKey(a => a.ChapitreId)
                .OnDelete(DeleteBehavior.Cascade);

            // Required Module relation for Chapitre via ModuleId with inverse navigation
            modelBuilder.Entity<Chapitre>()
                .HasOne(c => c.Module)
                .WithMany(m => m.Chapitres!)
                .HasForeignKey(c => c.ModuleId)
                .IsRequired();

          /*  modelBuilder.Entity<Semestre>()

                .HasMany<Module>(s=>s.Modules)
                .WithOne(m=>m.Sem)
                .HasForeignKey(e=>e.Id);
           */
        }

        public DbSet<Product> products { get; set; }
        public DbSet<Studant> studants { get; set; }
        public DbSet<Semestre> semestrees { get; set;}
        public DbSet<Module> modules { get; set; }
        public DbSet<Filiere> filieres { get; set; }
        public DbSet<Chapitre> chapitres { get; set; }
        public DbSet<Activite> activites { get; set; }

    }
}
