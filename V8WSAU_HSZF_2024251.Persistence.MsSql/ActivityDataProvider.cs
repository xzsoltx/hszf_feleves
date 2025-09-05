using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V8WSAU_HSZF_2024251.Model;

namespace V8WSAU_HSZF_2024251.Persistence.MsSql
{
    public interface IActivityDataProvider
    {
        ActivityEntity GetActivityEntityById(int id);
        List<ActivityEntity> GetAllActivityEntities();
        List<ActivityEntity> GetActivitiesByType(string type);

        void AddActivityEntity(ActivityEntity activity);
        void RemoveActivityEntity(int id);

        void SaveActivityChanges();
    }

    public class ActivityDataProvider : IActivityDataProvider
    {

        readonly AppDbContext context;
        public ActivityDataProvider(AppDbContext context)
        {
            this.context = context;
        }

        public void AddActivityEntity(ActivityEntity activity)
        {
            context.Activities.Add(activity);
            context.SaveChanges();
        }
        public List<ActivityEntity> GetAllActivityEntities()
        {
            return context.Activities.ToList();
        }
        public ActivityEntity GetActivityEntityById(int id)
        {
            return context.Activities.First(a => a.ActivityId == id);
        }
        public List<ActivityEntity> GetActivitiesByType(string type)
        {
            List<ActivityEntity> activities = context.Activities.ToList();
            List<ActivityEntity> filteredActivities = [];

            for (int i = 0; i < activities.Count; i++) 
            {
                if (activities[i].Type == type)
                {
                    filteredActivities.Add(activities[i]);
                }
            }
            return filteredActivities;
        }
        public void RemoveActivityEntity(int id)
        {
            context.Activities.Remove(context.Activities.First(a => a.ActivityId == id));
            context.SaveChanges();
        }
        public void SaveActivityChanges()
        {
            context.SaveChanges();
        }
    }
}
