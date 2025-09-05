using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V8WSAU_HSZF_2024251.Model;

namespace V8WSAU_HSZF_2024251.Persistence.MsSql
{
    public interface IFoodDataProvider
    {
        FoodEntity GetFoodEntityById(int id);
        List<FoodEntity> GetAllFoodEntities();

        void AddFoodEntity(FoodEntity food);
        void RemoveFoodEntity(int id);

        void SaveFoodChanges();
    }

    public class FoodDataProvider : IFoodDataProvider
    {

        readonly AppDbContext context;
        public FoodDataProvider(AppDbContext context)
        {
            this.context = context;
        }

        public void AddFoodEntity(FoodEntity food)
        {
            context.Foods.Add(food);
            context.SaveChanges();
        }
        public List<FoodEntity> GetAllFoodEntities()
        {
            return context.Foods.ToList();
        }
        public FoodEntity GetFoodEntityById(int id)
        {
            return context.Foods.First(f => f.FoodId == id);
        }
        public void RemoveFoodEntity(int id)
        {
            context.Foods.Remove(context.Foods.First(f => f.FoodId == id));
            context.SaveChanges();
        }
        public void SaveFoodChanges()
        {
            context.SaveChanges();
        }
    }
}
