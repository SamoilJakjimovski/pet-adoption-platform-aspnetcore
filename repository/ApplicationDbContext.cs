using domain.Identity;
using domain.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PetAdoptionCenter.Domain.Models;
using PetAdoptionCenter.Domain.OtherModels;
using System.Collections.Generic;

namespace repository
{
    public class ApplicationDbContext : IdentityDbContext<PetAdoptionCenterUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
      
        public DbSet<Pet> Pet { get; set; } = default!;
        public DbSet<AdoptionApplication> AdoptionApplication { get; set; } = default!;
        public DbSet<Agency> Agencies { get; set; } = default!;

    }


}
