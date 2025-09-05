using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using V8WSAU_HSZF_2024251.Model;

namespace V8WSAU_HSZF_2024251.Persistence.MsSql
{
    public class Root
    {
        public List<PetEntity> pets {  get; set; }
        public List<FoodEntity> foods { get; set; }
        public List<ActivityEntity> activities { get; set; }
    }
}
