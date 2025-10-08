//using CarbonCreditMarketplace.Repositories.DuyNP.Entities;
//using CarbonCreditMarketplace.Repositories.DuyNP.Entities.CarbonCreditManager.Models;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Configuration;
//using System;
//using System.Collections.Generic;
//using System.ComponentModel.Design;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CarbonCreditMarketplace.Repositories.DuyNP.Data
//{
//    public partial class FA25_PRN222_SE1834_G1_CarbonCreditMarketplaceContexts : DbContext
//    {
//        public FA25_PRN222_SE1834_G1_CarbonCreditMarketplaceContexts()
//        {
//        }

//        public FA25_PRN222_SE1834_G1_CarbonCreditMarketplaceContexts(DbContextOptions<FA25_PRN222_SE1834_G1_CarbonCreditMarketplaceContexts> options)
//            : base(options)
//        {
//        }
//        public virtual DbSet<UserDuyNp> UserDuyNps { get; set; }
//        public virtual DbSet<ProjectDuyNp> Projects { get; set; }
//        public virtual DbSet<TaskDuyNp> Tasks { get; set; }  
//        public static string GetConnectionString(string connectionStringName)
//        {
//            var config = new ConfigurationBuilder()
//                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
//                .AddJsonFile("appsettings.json")
//                .Build();

//            string connectionString = config.GetConnectionString(connectionStringName);
//            return connectionString;
//        }

//        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//            => optionsBuilder.UseSqlServer(GetConnectionString("DefaultConnection")).UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
//    }
//}
