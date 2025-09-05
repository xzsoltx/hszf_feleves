using ConsoleTools;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Identity.Client;
using System.Data;
using System.Runtime.CompilerServices;
using System.Text.Json;
using V8WSAU_HSZF_2024251.Application;
using V8WSAU_HSZF_2024251.Model;
using V8WSAU_HSZF_2024251.Persistence.MsSql;

namespace V8WSAU_HSZF_2024251.Console
{
    internal class Program
    {
        public delegate void MyEventHandler(string message);
        public static class EventClass
        {
            public static event MyEventHandler WarningThresholdReached;
            public static void TriggerEvent(string message)
            {
                var handler = WarningThresholdReached;
                WarningThresholdReached?.Invoke(message);
            }
        }

        private static void OnThresholdReached(string message)
        {
            System.Console.WriteLine($"Event received: {message}");
        }

        private static int currentPage = 0;
        private static int pageSize = 10;

        private static void DisplayCurrentPage(List<string> list)
        {
            var pageItems = GetPage(currentPage, list);
            System.Console.WriteLine($"--- {currentPage + 1}. page ---");
            foreach (var item in pageItems)
            {
                System.Console.WriteLine(item);
            }
        }

        private static List<string> GetPage(int page, List<string> list)
        {
            
            return list.Skip(page * pageSize).Take(pageSize).ToList();
        }

        private static void NextPage(List<string> list)
        {
            if ((currentPage + 1) * pageSize < list.Count)
            {
                currentPage++;
            }
            else
            {
                System.Console.WriteLine("This is the last page.");
                System.Console.ReadKey(true);
            }
        }

        private static void PreviousPage()
        {
            if (currentPage > 0)
            {
                currentPage--;
            }
            else
            {
                System.Console.WriteLine("This is the first page.");
                System.Console.ReadKey(true);
            }
        }


        private const string MainDirectory = "Reports";

        public static void CreateMainDirectory()
        {
            if (!Directory.Exists(MainDirectory))
            {
                Directory.CreateDirectory(MainDirectory);
            }
        }

        public static void CreatePetSubDirectory(string petName)
        {
            string petDir = Path.Combine(MainDirectory, petName);
            if (!Directory.Exists(petDir))
            {
                Directory.CreateDirectory(petDir);
            }
        }

        public static void ExportPetData(string petName, PetEntity pet, List<ActivityEntity> activities)
        {
            string petDir = Path.Combine(MainDirectory, petName);
            CreatePetSubDirectory(petName);

            string fileName = $"{petName}_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
            string filePath = Path.Combine(petDir, fileName);

            string jsonPetData = JsonSerializer.Serialize(pet, new JsonSerializerOptions { WriteIndented = true });

            jsonPetData += JsonSerializer.Serialize(activities, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, jsonPetData);
            System.Console.WriteLine($"Pet's data saved: {filePath}");
        }


        static void Main(string[] args)
        {
            System.Console.WriteLine("Starting application...");

            EventClass.WarningThresholdReached += OnThresholdReached;
           

            var host = Host.CreateDefaultBuilder()
                .ConfigureServices((hostContext, services) =>
                {
                    services.AddScoped<AppDbContext>();
                    services.AddSingleton<IFoodDataProvider, FoodDataProvider>();
                    services.AddSingleton<IFoodService, FoodService>();
                    services.AddSingleton<IActivityDataProvider, ActivityDataProvider>();
                    services.AddSingleton<IActivityService, ActivityService>();
                    services.AddSingleton<IPetDataProvider, PetDataProvider>();
                    services.AddSingleton<IPetService, PetService>();
                })
                .Build();

            host.Start();

            using IServiceScope serviceScope = host.Services.CreateScope();
            IPetService petService = host.Services.GetRequiredService<IPetService>();
            IActivityService activityService = host.Services.GetRequiredService<IActivityService>();
            IFoodService foodService = host.Services.GetRequiredService<IFoodService>();

            Random random = new Random();
            int loadingTime = random.Next(2000, 4001);

            //Loading animation
            int elapsed = 0;
            while (elapsed < loadingTime)
            {
                System.Console.WriteLine("Starting application...");
                System.Console.Write("\r[");
                for (int i = 0; i < 20; i++)
                {
                    if (i < (elapsed / (loadingTime / 20)))
                    {
                        System.Console.Write("#");
                    }
                    else
                    {
                        System.Console.Write(" ");
                    }
                }
                System.Console.Write("]");

                Thread.Sleep(100);
                elapsed += 100;
                System.Console.Clear();
            }

            ConsoleKeyInfo keyInfo;
            do
            {
                System.Console.Clear();
                System.Console.WriteLine("\r[####################]");
                System.Console.WriteLine("Application has started, press [enter] to continue! 🚀");

                keyInfo = System.Console.ReadKey();
            }
            while (keyInfo.Key != ConsoleKey.Enter);


            var petSubMenu = new ConsoleMenu()
                .Add("List All Pets", () =>
                {
                    List<PetEntity> pets = petService.GetPets();

                    foreach (PetEntity pet in pets)
                    {
                        System.Console.WriteLine(pet.ToString());
                    }

                    System.Console.WriteLine("Press [enter] to go Back!");
                    System.Console.ReadLine();
                })
                .Add("Add New Pet", () =>
                {
                    System.Console.WriteLine("Name:");
                    string name = System.Console.ReadLine();
                    System.Console.WriteLine("Sex:");
                    string sex = System.Console.ReadLine();
                    System.Console.WriteLine("Species:");
                    string species = System.Console.ReadLine();
                    System.Console.WriteLine("Age:");
                    int age = int.Parse(System.Console.ReadLine());
                    System.Console.WriteLine("Living Space:");
                    string livingSpace = System.Console.ReadLine();

                    PetEntity pet = new PetEntity
                    {
                        Name = name,
                        Sex = sex,
                        Species = species,
                        Age = age,
                        LivingSpace = livingSpace,
                    };

                    petService.AddPet(pet);
                    petService.SavePetChanges();

                    System.Console.WriteLine("Press [enter] to go Back!");
                    System.Console.ReadLine();
                })
                .Add("Modify Pet", () =>
                {
                    System.Console.WriteLine("Which pet do you want to modify?");
                    System.Console.WriteLine("Name:");
                    string name = System.Console.ReadLine();
                    List<PetEntity> pets = petService.GetPetsByName(name);
                    foreach (PetEntity pet in pets)
                    {
                        System.Console.WriteLine(pet.ToString());
                    }
                    System.Console.WriteLine("Id:");
                    int id = int.Parse(System.Console.ReadLine());

                    System.Console.WriteLine("Which property do you want to modify?");
                    System.Console.WriteLine("name/sex/species/age/livingspace");
                    string property = System.Console.ReadLine();

                    System.Console.WriteLine("New Value:");
                    string value = System.Console.ReadLine();

                    if (property == "name")
                    {
                        petService.GetPetById(id).Name = value;
                    }
                    else if (property == "sex")
                    {
                        petService.GetPetById(id).Sex = value;
                    }
                    else if (property == "species")
                    {
                        petService.GetPetById(id).Species = value;
                    }
                    else if (property == "age")
                    {
                        petService.GetPetById(id).Age = int.Parse(value);
                    }
                    else if (property == "livingspace")
                    {
                        petService.GetPetById(id).LivingSpace = value;
                    }
                    else
                    {
                        System.Console.WriteLine("Wrong property!");
                    }
                    petService.SavePetChanges();

                    System.Console.WriteLine("Press [enter] to go Back!");
                    System.Console.ReadLine();

                })
                .Add("Delete Pet", () =>
                {
                    System.Console.WriteLine("Which pet do you want to delete?");
                    System.Console.WriteLine("Name:");
                    string name = System.Console.ReadLine();
                    List<PetEntity> pets = petService.GetPetsByName(name);
                    foreach (PetEntity pet in pets)
                    {
                        System.Console.WriteLine(pet.ToString());
                    }
                    System.Console.WriteLine("Id:");
                    int id = int.Parse(System.Console.ReadLine());
                    petService.RemovePet(id);
                    petService.SavePetChanges();
                })
                .Add("Back", (thismenu) => thismenu.CloseMenu());

            var activitySubMenu = new ConsoleMenu()
                .Add("List All Activities", () =>
                {
                    List<ActivityEntity> activities = activityService.GetAllActivities();

                    var list = new List<string>();
                    foreach (var activity in activities)
                    {
                        list.Add(activity.ToString());
                    }


                    ConsoleKey key;

                    do
                    {
                        System.Console.Clear();
                        DisplayCurrentPage(list);

                        System.Console.WriteLine("\n Navigation: [N]ext page, [P]revious page, [Q]uit");
                        key = System.Console.ReadKey(true).Key;

                        if (key == ConsoleKey.N)
                            NextPage(list);
                        else if (key == ConsoleKey.P)
                            PreviousPage();

                    } while (key != ConsoleKey.Q);


                    System.Console.WriteLine("Press [enter] to go Back!");
                    System.Console.ReadLine();
                })
                .Add("List All Activities Order By Date", () =>
                {
                    List<ActivityEntity> activities = activityService.GetAllActivitiesOrderByDateAscending();

                    var list = new List<string>();
                    foreach (var activity in activities)
                    {
                        list.Add(activity.ToString());
                    }


                    ConsoleKey key;

                    do
                    {
                        System.Console.Clear();
                        DisplayCurrentPage(list);

                        System.Console.WriteLine("\n Navigation: [N]ext page, [P]revious page, [Q]uit");
                        key = System.Console.ReadKey(true).Key;

                        if (key == ConsoleKey.N)
                            NextPage(list);
                        else if (key == ConsoleKey.P)
                            PreviousPage();

                    } while (key != ConsoleKey.Q);


                    System.Console.WriteLine("Press [enter] to go Back!");
                    System.Console.ReadLine();
                })
                .Add("List All Activities Order By Type", () =>
                {
                    List<ActivityEntity> activities = activityService.GetAllActivityEntitiesOrderByTypeAscending();

                    var list = new List<string>();
                    foreach (var activity in activities)
                    {
                        list.Add(activity.ToString());
                    }


                    ConsoleKey key;

                    do
                    {
                        System.Console.Clear();
                        DisplayCurrentPage(list);

                        System.Console.WriteLine("\n Navigation: [N]ext page, [P]revious page, [Q]uit");
                        key = System.Console.ReadKey(true).Key;

                        if (key == ConsoleKey.N)
                            NextPage(list);
                        else if (key == ConsoleKey.P)
                            PreviousPage();

                    } while (key != ConsoleKey.Q);


                    System.Console.WriteLine("Press [enter] to go Back!");
                    System.Console.ReadLine();
                })
                .Add("Add New Activity", () =>
                {
                    System.Console.WriteLine("Type:");
                    string type = System.Console.ReadLine();
                    System.Console.WriteLine("Date:");
                    DateTime date = DateTime.Parse(System.Console.ReadLine());
                    System.Console.WriteLine("Comments:");
                    string comments = System.Console.ReadLine();

                    System.Console.WriteLine("With which pet?");
                    System.Console.WriteLine("Name:");
                    string name = System.Console.ReadLine();
                    List<PetEntity> pets = petService.GetPetsByName(name);
                    foreach (PetEntity pet in pets)
                    {
                        System.Console.WriteLine(pet.ToString);
                    }
                    System.Console.WriteLine("Id:");
                    int petEntityFK = int.Parse(System.Console.ReadLine());

                    ActivityEntity activity = new ActivityEntity
                    {
                        Type = type,
                        Date = date,
                        Comments = comments,
                        PetEntityFK = petEntityFK
                    };

                    if (type == "feeding" || type == "Feeding")
                    {
                        System.Console.WriteLine("With which food?");

                        List<FoodEntity> foods = foodService.GetAllFoods();
                        foreach (FoodEntity food in foods)
                        {
                            System.Console.WriteLine(food.ToString());
                        }

                        System.Console.WriteLine("Id:");
                        int foodEntityFK = int.Parse(System.Console.ReadLine());

                        System.Console.WriteLine("Consumed amount:");
                        float consumed = float.Parse(System.Console.ReadLine());

                        foodService.GetFoodById(foodEntityFK).Quantity -= consumed;
                        foodService.SaveFoodChanges();

                        activity.FoodEntityFK = foodEntityFK;
                        activity.Consumed = consumed;

                        if (foodService.GetFoodById(foodEntityFK).Quantity
                        <= foodService.GetFoodById(foodEntityFK).WarningThreshold)
                        {
                            EventClass.TriggerEvent("Warning! The food is almost out.");
                        }

                    }
                    activityService.AddActivity(activity);
                    activityService.SaveActivityChanges();

                    System.Console.WriteLine("Press [enter] to go Back!");
                    System.Console.ReadLine();
                })
                .Add("Modify Activity", () =>
                {
                    System.Console.WriteLine("Which activity do you want to modify?");
                    System.Console.WriteLine("Type:");
                    string type = System.Console.ReadLine();
                    List<ActivityEntity> activities = activityService.GetActivitiesByType(type);
                    foreach (ActivityEntity activity in activities)
                    {
                        System.Console.WriteLine(activities.ToString());
                    }
                    System.Console.WriteLine("Id:");
                    int id = int.Parse(System.Console.ReadLine());

                    System.Console.WriteLine("Which property do you want to modify?");
                    System.Console.WriteLine("type/date/comments/petId/foodId/consumed");

                    string property = System.Console.ReadLine();
                    System.Console.WriteLine("New Value:");
                    string value = System.Console.ReadLine();

                    if (property == "type")
                    {
                        activityService.GetActivityById(id).Type = value;
                    }
                    else if (property == "date")
                    {
                        activityService.GetActivityById(id).Date = DateTime.Parse(value);
                    }
                    else if (property == "comments")
                    {
                        activityService.GetActivityById(id).Comments = value;
                    }
                    else if (property == "petId")
                    {
                        activityService.GetActivityById(id).PetEntityFK = int.Parse(value);
                    }
                    else if (property == "foodId")
                    {
                        int foodId = (int)activityService.GetActivityById(id).FoodEntityFK;

                        foodService.GetFoodById(foodId).Quantity += (float)activityService.GetActivityById(id).Consumed;
                        foodService.GetFoodById(int.Parse(value)).Quantity -= (float)activityService.GetActivityById(id).Consumed;
                        foodService.SaveFoodChanges();

                        activityService.GetActivityById(id).FoodEntityFK = int.Parse(value);

                        if (foodService.GetFoodById(int.Parse(value)).Quantity
                        <= foodService.GetFoodById(int.Parse(value)).WarningThreshold)
                        {
                            EventClass.TriggerEvent("Warning! The food is almost out.");
                        }
                    }
                    else if (property == "consumed")
                    {
                        float newC = float.Parse(value);
                        float oldC = (float)activityService.GetActivityById(id).Consumed;
                        float difference = oldC - newC;

                        activityService.GetActivityById(id).Consumed = float.Parse(value);

                        int foodId = (int)activityService.GetActivityById(id).FoodEntityFK;

                        foodService.GetFoodById(foodId).Quantity += difference;
                        foodService.SaveFoodChanges();

                        if (foodService.GetFoodById(foodId).Quantity
                        <= foodService.GetFoodById(foodId).WarningThreshold)
                        {
                            EventClass.TriggerEvent("Warning! The food is almost out.");
                        }
                    }
                    else
                    {
                        System.Console.WriteLine("Wrong property!");
                    }
                    activityService.SaveActivityChanges();

                    

                    System.Console.WriteLine("Press [enter] to go Back!");
                    System.Console.ReadLine();

                })
                .Add("Delete Activity", () =>
                {
                    System.Console.WriteLine("Which activity do you want to delete?");
                    System.Console.WriteLine("Type:");
                    string type = System.Console.ReadLine();
                    List<ActivityEntity> activities = activityService.GetActivitiesByType(type);
                    foreach (ActivityEntity activity in activities)
                    {
                        System.Console.WriteLine(activities.ToString());
                    }
                    System.Console.WriteLine("Id:");
                    int id = int.Parse(System.Console.ReadLine());

                    if(type == "feeding" || type == "Feeding")
                    {
                        int foodId = (int)activityService.GetActivityById(id).FoodEntityFK;
                        foodService.GetFoodById(foodId).Quantity += (float)activityService.GetActivityById(id).Consumed;
                        foodService.SaveFoodChanges();
                    }

                    activityService.RemoveActivity(id);
                    activityService.SaveActivityChanges();
                })
                .Add("Back", (thismenu) => thismenu.CloseMenu());

            var foodSubMenu = new ConsoleMenu()
                .Add("List All Foods", () =>
                {
                    List<FoodEntity> foods = foodService.GetAllFoods();

                    foreach (FoodEntity food in foods)
                    {
                        System.Console.WriteLine(food.ToString());
                    }

                    System.Console.WriteLine("Press [enter] to go Back!");
                    System.Console.ReadLine();
                })
                .Add("Add New Food", () =>
                {
                    System.Console.WriteLine("Name:");
                    string name = System.Console.ReadLine();
                    System.Console.WriteLine("Quantity:");
                    float quantity = float.Parse(System.Console.ReadLine());
                    System.Console.WriteLine("Unit Of Measurement:");
                    string unitOfMeasurement = System.Console.ReadLine();
                    System.Console.WriteLine("Warning Threshold (must be lower than quantity):");
                    float warningThreshold = float.Parse(System.Console.ReadLine());

                    if(warningThreshold >= quantity)
                    {
                        System.Console.WriteLine("Wrong Warning Thershold or Quantitty");
                    }
                    else
                    {
                        FoodEntity food = new FoodEntity
                        {
                            Name = name,
                            Quantity = quantity,
                            UnitOfMeasurement = unitOfMeasurement,
                            WarningThreshold = warningThreshold
                        };
                        foodService.AddFood(food);
                        foodService.SaveFoodChanges();
                    }
                    
                    System.Console.WriteLine("Press [enter] to go Back!");
                    System.Console.ReadLine();
                })
                .Add("Modify Food", () =>
                {
                    System.Console.WriteLine("Which food do you want to modify?");
                    System.Console.WriteLine("Id:");
                    int id = int.Parse(System.Console.ReadLine());
                    FoodEntity food = foodService.GetFoodById(id);

                    System.Console.WriteLine("Which property do you want to modify?");
                    System.Console.WriteLine("name/quantity/unitofmeasurement/warningthreshold");
                    string property = System.Console.ReadLine();

                    System.Console.WriteLine("New Value:");
                    string value = System.Console.ReadLine();

                    if (property == "name")
                    {
                        foodService.GetFoodById(id).Name = value;
                    }
                    else if (property == "quantity")
                    {
                        if (foodService.GetFoodById(id).WarningThreshold >= foodService.GetFoodById(id).Quantity)
                        {
                            System.Console.WriteLine("Wrong Warning Thershold or Quantitty");
                        }
                        else
                        {
                            foodService.GetFoodById(id).Quantity = float.Parse(value);
                        }                      
                    }
                    else if (property == "unitofmeasurement")
                    {
                        foodService.GetFoodById(id).UnitOfMeasurement = value;
                    }
                    else if (property == "warningthreshold")
                    {
                        if (foodService.GetFoodById(id).WarningThreshold >= foodService.GetFoodById(id).Quantity)
                        {
                            System.Console.WriteLine("Wrong Warning Thershold or Quantitty");
                        }
                        else
                        {
                            foodService.GetFoodById(id).WarningThreshold = float.Parse(value);
                        }              
                    }
                    else 
                    {
                        System.Console.WriteLine("Wrong property!");
                    }
                    foodService.SaveFoodChanges();

                    if (foodService.GetFoodById(id).Quantity
                        <= foodService.GetFoodById(id).WarningThreshold)
                    {
                        EventClass.TriggerEvent("Warning! The food is almost out.");
                    }

                    System.Console.WriteLine("Press [enter] to go Back!");
                    System.Console.ReadLine();

                })
                .Add("Back", (thismenu) => thismenu.CloseMenu());

            var reportSubMenu = new ConsoleMenu()
                .Add("Create Pet Report", () =>
                {
                    CreateMainDirectory();

                    System.Console.WriteLine("Which pets data do you want to export?");
                    System.Console.WriteLine("Name:");
                    string name = System.Console.ReadLine();
                    List<PetEntity> pets = petService.GetPetsByName(name);
                    foreach (PetEntity pet in pets)
                    {
                        System.Console.WriteLine(pet.ToString());
                    }
                    System.Console.WriteLine("Id:");
                    int id = int.Parse(System.Console.ReadLine());

                    ExportPetData(name, petService.GetPetById(id), activityService.GetAllActivityOfSpecificPet(id));

                    System.Console.WriteLine("Press [enter] to go Back!");
                    System.Console.ReadLine();
                })
                .Add("Create Food Report", () =>
                {
                    CreateMainDirectory();

                    List<FoodEntity> foods = foodService.GetAllFoods();

                    string fileName = $"FoodStatistics_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                    string filePath = Path.Combine(MainDirectory, fileName);
                    string jsonData = "";

                    foreach (FoodEntity food in foods)
                    {
                        jsonData += JsonSerializer.Serialize(food, new JsonSerializerOptions { WriteIndented = true });
                        List<ActivityEntity> feedings = activityService.GetAllActivityOfSpecificFood(food.FoodId);
                        jsonData += JsonSerializer.Serialize(feedings, new JsonSerializerOptions { WriteIndented = true });
                    }

                    File.WriteAllText(filePath, jsonData);
                    System.Console.WriteLine($"Foods data saved: {filePath}");

                    System.Console.WriteLine("Press [enter] to go Back!");
                    System.Console.ReadLine();
                })
                .Add("Back", (thismenu) => thismenu.CloseMenu());

            var menu = new ConsoleMenu()
                .Add("Pets", () =>
                {
                    petSubMenu.Show();
                })
                .Add("Activities", () =>
                {
                    activitySubMenu.Show();
                })
                .Add("Foods", () =>
                {
                    foodSubMenu.Show();
                })
                .Add("Reports", () =>
                {
                    reportSubMenu.Show();
                })
                .Add("Specific Pets Activities", () =>
                {
                    System.Console.WriteLine("Which pets activities do you want to read?");
                    System.Console.WriteLine("Name:");
                    string name = System.Console.ReadLine();
                    List<PetEntity> pets = petService.GetPetsByName(name);
                    foreach (PetEntity pet in pets)
                    {
                        System.Console.WriteLine(pet.ToString());
                    }
                    System.Console.WriteLine("Id:");
                    int id = int.Parse(System.Console.ReadLine());
                    List<ActivityEntity> activities = activityService
                    .GetAllActivityOfSpecificPet(id);

                    var list = new List<string>();
                    foreach (var activity in activities)
                    {
                        list.Add(activity.ToString());
                    }


                    ConsoleKey key;

                    do
                    {
                        System.Console.Clear();
                        DisplayCurrentPage(list); // Megjelenítjük az aktuális oldal elemeit

                        System.Console.WriteLine("\nNavigáció: [N] Következő oldal, [P] Előző oldal, [Q] Kilépés");
                        key = System.Console.ReadKey(true).Key;

                        if (key == ConsoleKey.N)
                            NextPage(list);
                        else if (key == ConsoleKey.P)
                            PreviousPage();

                    } while (key != ConsoleKey.Q);


                    System.Console.WriteLine("Press [enter] to go Back!");
                    System.Console.ReadLine();

                })
                .Add("Exit", () =>
                {
                    Environment.Exit(0);
                });


            menu.Show();

        }
    }
}
