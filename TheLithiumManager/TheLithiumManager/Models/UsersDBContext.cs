using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace TheLithiumManager.Models
{
    public class UsersDBContext:DbContext
    {
        public DbSet<LoginData> UserLogins { get; set; }

        public DbSet<Patients> AllPatients { get; set; }

        public DbSet <Patient> Patient { get;set; }

        public DbSet<Protocol> Protocols { get; set; }  

        public DbSet<ProtocolsHistory> ProtocolsHistory { get; set; }

        public DbSet<Providers> Providers { get; set; }

        public DbSet<Appointments> Appointments { get; set; }


    }
}