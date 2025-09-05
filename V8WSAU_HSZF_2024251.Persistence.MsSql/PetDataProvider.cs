using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V8WSAU_HSZF_2024251.Model;

namespace V8WSAU_HSZF_2024251.Persistence.MsSql
{
    public interface IPetDataProvider
    {
        //1000: Implement
        PetEntity GetPetById(int Id);
        List<PetEntity> GetAllPetEntities();
        List<PetEntity> GetPetEntitiesByName(string Name);

        void AddPet(PetEntity pet);
        void RemovePet(int Id);
        void SavePetChanges();
    }

    public class PetDataProvider : IPetDataProvider
    {
        private readonly AppDbContext context;
        public PetDataProvider(AppDbContext context)
        {
            this.context = context;
        }


        public PetEntity GetPetById(int Id)
        {
            return context.Pets.First(p => p.PetId == Id);
        }
        public List<PetEntity> GetAllPetEntities()
        {
            return context.Pets.ToList();
        }
        public List<PetEntity> GetPetEntitiesByName(string Name)
        {
            List<PetEntity> pets = context.Pets.ToList();
            List<PetEntity> filteredPets = [];

            for (int i = 0; i < pets.Count; i++)
            {
                if (pets[i].Name == Name)
                {
                    filteredPets.Add(pets[i]);
                }
            }
            return filteredPets;
        }

        public void AddPet(PetEntity pet)
        {
            context.Pets.Add(pet);
            context.SaveChanges();
        }
        public void RemovePet(int Id)
        {
            context.Pets.Remove(context.Pets.First(p => p.PetId == Id));
            context.SaveChanges();
        }

        public void SavePetChanges()
        {
            context.SaveChanges();
        }
    }
}
