using full_project_banck_web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace full_project_banck_web.data
{
    public class appdbcontext:IdentityDbContext<IdentityUser>
    {

        public appdbcontext(DbContextOptions<appdbcontext>options):base(options) 
        {
            
        }

        public DbSet<users> user { get; set; }
        public DbSet<accunt> accunt { get;set; }
        public DbSet<diposettry>diposet { get; set; }
        //public DbSet<clint> clints { get; set; }


    }
}
