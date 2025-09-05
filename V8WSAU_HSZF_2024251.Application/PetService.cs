using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V8WSAU_HSZF_2024251.Model;
using V8WSAU_HSZF_2024251.Persistence.MsSql;

namespace V8WSAU_HSZF_2024251.Application
{
    public interface IPetService
    {
        List<PetEntity> GetPetsByName(string name);
        List<PetEntity> GetPets();
        PetEntity GetPetById(int Id);

        void AddPet(PetEntity pet);
        void RemovePet(int Id);
        void SavePetChanges();
    }

    public class PetService : IPetService
    {
        private readonly IPetDataProvider petDataProvider;
        public PetService(IPetDataProvider petDataProvider)
        {
            this.petDataProvider = petDataProvider;
        }

        public List<PetEntity> GetPetsByName(string name)
        {
            //1000: Implement

            return petDataProvider.GetPetEntitiesByName(name);
        }
        public List<PetEntity> GetPets()
        {
            return petDataProvider.GetAllPetEntities();
        }
        public PetEntity GetPetById(int id)
        {
            return petDataProvider.GetPetById(id);
        }

        public void AddPet(PetEntity pet)
        {
            petDataProvider.AddPet(pet);
        }
        public void RemovePet(int Id)
        {
            petDataProvider.RemovePet(Id);
        }
        public void SavePetChanges()
        {
            petDataProvider.SavePetChanges();
        }
    }
}
