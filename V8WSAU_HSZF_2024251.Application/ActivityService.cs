using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V8WSAU_HSZF_2024251.Model;
using V8WSAU_HSZF_2024251.Persistence.MsSql;

namespace V8WSAU_HSZF_2024251.Application
{
    public interface IActivityService
    {
        ActivityEntity GetActivityById(int id);
        List<ActivityEntity> GetAllActivities();
        List<ActivityEntity> GetActivitiesByType(string type);

        List<ActivityEntity> GetAllActivitiesOrderByDateAscending();

        List<ActivityEntity> GetAllActivityEntitiesOrderByTypeAscending();

        List<ActivityEntity> GetAllActivityOfSpecificPet(int id);
        List<ActivityEntity> GetAllActivityOfSpecificFood(int id);

        void AddActivity(ActivityEntity activity);
        void RemoveActivity(int id);

        void SaveActivityChanges();
    }
    public class ActivityService : IActivityService
    {
        private readonly IActivityDataProvider activityDataProvider;
        public ActivityService(IActivityDataProvider activityDataProvider)
        {
            this.activityDataProvider = activityDataProvider;
        }

        public void AddActivity(ActivityEntity activity)
        {
            activityDataProvider.AddActivityEntity(activity);
        }

        public List<ActivityEntity> GetActivitiesByType(string type)
        {
            return activityDataProvider.GetActivitiesByType(type);
        }

        public ActivityEntity GetActivityById(int id)
        {
            return activityDataProvider.GetActivityEntityById(id);
        }

        public List<ActivityEntity> GetAllActivities()
        {
            return activityDataProvider.GetAllActivityEntities();
        }

        public void RemoveActivity(int id)
        {
            activityDataProvider.RemoveActivityEntity(id);
        }

        public void SaveActivityChanges()
        {
            activityDataProvider.SaveActivityChanges();
        }

        public List<ActivityEntity> GetAllActivitiesOrderByDateAscending()
        {
            return activityDataProvider
                .GetAllActivityEntities()
                .OrderBy(a => a.Date)
                .ToList();
        }

        public List<ActivityEntity> GetAllActivityEntitiesOrderByTypeAscending()
        {
            return activityDataProvider
                .GetAllActivityEntities()
                .OrderBy(a => a.Type)
                .ToList();
        }

        public List<ActivityEntity> GetAllActivityOfSpecificPet(int id)
        {
            List<ActivityEntity> activities = activityDataProvider.GetAllActivityEntities();

            List<ActivityEntity> filtered = new List<ActivityEntity>();

            foreach (ActivityEntity activityEntity in activities)
            {
                if(activityEntity.PetEntityFK ==  id)
                {
                    filtered.Add(activityEntity);
                }
            }
            return filtered;
        }

        public List<ActivityEntity> GetAllActivityOfSpecificFood(int id)
        {
            List<ActivityEntity> activities = activityDataProvider.GetAllActivityEntities();

            List<ActivityEntity> filtered = new List<ActivityEntity>();

            foreach (ActivityEntity activityEntity in activities)
            {
                if (activityEntity.FoodEntityFK == id)
                {
                    filtered.Add(activityEntity);
                }
            }
            return filtered;
        }
    }
}
