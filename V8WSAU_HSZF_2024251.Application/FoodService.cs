using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V8WSAU_HSZF_2024251.Model;
using V8WSAU_HSZF_2024251.Persistence.MsSql;

namespace V8WSAU_HSZF_2024251.Application
{
    public interface IFoodService
    {
        FoodEntity GetFoodById(int id);
        List<FoodEntity> GetAllFoods();

        void AddFood(FoodEntity food);
        void RemoveFood(int id);

        void SaveFoodChanges();
    }
    public class FoodService : IFoodService
    {
        private readonly IFoodDataProvider foodDataProvider;
        public FoodService(IFoodDataProvider foodDataProvider)
        {
            this.foodDataProvider = foodDataProvider;
        }

        public void AddFood(FoodEntity food)
        {
            foodDataProvider.AddFoodEntity(food);
        }

        public List<FoodEntity> GetAllFoods()
        {
            return foodDataProvider.GetAllFoodEntities();
        }

        public FoodEntity GetFoodById(int id)
        {
            return foodDataProvider.GetFoodEntityById(id);
        }

        public void RemoveFood(int id)
        {
            foodDataProvider.RemoveFoodEntity(id);
        }

        public void SaveFoodChanges()
        {
            foodDataProvider.SaveFoodChanges();
        }
    }
}
