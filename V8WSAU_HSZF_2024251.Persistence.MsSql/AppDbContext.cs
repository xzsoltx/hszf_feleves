using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V8WSAU_HSZF_2024251.Model;

namespace V8WSAU_HSZF_2024251.Persistence.MsSql
{
    public class AppDbContext : DbContext
    {
        public DbSet<PetEntity> Pets { get; set; }
        public DbSet<FoodEntity> Foods { get; set; }
        public DbSet<ActivityEntity> Activities { get; set; }
        public AppDbContext() 
        {
            bool exists = false;
            if (Database.CanConnect())
            {
                exists = true;
            }
            Database.EnsureCreated();
            if(!exists)
            { 
                SeedSampleDataBase(); 
            }
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connStr = @"Server=(LocalDB)\MsSqlLocalDB;Database=PetRegistryDB;Trusted_Connection=True";
            optionsBuilder.UseLazyLoadingProxies().UseSqlServer(connStr);
        }

        private void SeedSampleDataBase()
        {
            ChangeTracker.Clear();

            string jsonFilePath = "data.json";
            string jsonData = File.ReadAllText(jsonFilePath, Encoding.UTF8);
            var root = JsonConvert.DeserializeObject<Root>(jsonData);

            if(!Pets.Any() && !Foods.Any() && !Activities.Any())
            {
                //Database.ExecuteSqlRaw("SET IDENTITY_INSERT [dbo].[Foods] OFF");
                foreach (var item in root.foods)
                {
                    ;
                    var foodEntity = new FoodEntity
                    {
                        Name = item.Name,
                        Quantity = item.Quantity,
                        UnitOfMeasurement = item.UnitOfMeasurement,
                        WarningThreshold = item.WarningThreshold
                    };
                    Foods.Add(foodEntity);
                    ;
                }
                SaveChanges();
                ;


                //from *EntityJson lists to *Entity to DB
                foreach (var item in root.pets)
                {
                    var petEntity = new PetEntity
                    {
                        Name = item.Name,
                        Sex = item.Sex,
                        Species = item.Species,
                        Age = item.Age,
                        LivingSpace = item.LivingSpace
                    };
                    Pets.Add(petEntity);
                }
                SaveChanges();


                //from json to entity to DB
                foreach (var item in root.activities)
                {
                    var activityEntity = new ActivityEntity
                    {
                        Date = item.Date,
                        Type = item.Type,
                        Comments = item.Comments,
                        FoodEntityFK = item.FoodEntityFK,
                        Consumed = item.Consumed,
                        PetEntityFK = item.PetEntityFK
                    };
                    Activities.Add(activityEntity);
                }
                SaveChanges();
            }
        }

    }
}
