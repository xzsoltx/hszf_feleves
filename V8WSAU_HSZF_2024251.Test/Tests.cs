using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using V8WSAU_HSZF_2024251.Application;
using V8WSAU_HSZF_2024251.Model;
using V8WSAU_HSZF_2024251.Persistence.MsSql;

namespace V8WSAU_HSZF_2024251.Test
{
    internal class Tests
    {
        [TestFixture]
        public class PetServiceTest
        {
            private Mock<IPetDataProvider> mockPetDataProvider;
            private PetService petService;

            [SetUp]
            public void Setup()
            {
                mockPetDataProvider = new Mock<IPetDataProvider>();
                petService = new PetService(mockPetDataProvider.Object);
            }

            [Test]
            public void GetPetsByName_ShouldReturnListOfPets_WhenNameMatches()
            {
                string name = "Buddy";
                var expectedPets = new List<PetEntity>
                {
                    new PetEntity { PetId = 1, Name = "Buddy", Species = "Dog", Age = 5 }
                };
                mockPetDataProvider.Setup(dp => dp.GetPetEntitiesByName(name)).Returns(expectedPets);

                var result = petService.GetPetsByName(name);

                Assert.That(result, Is.Not.Null);
                Assert.That(result.Count, Is.EqualTo(1));
                Assert.That(result.First().Name, Is.EqualTo("Buddy"));
                mockPetDataProvider.Verify(dp => dp.GetPetEntitiesByName(name), Times.Once);
            }

            [Test]
            public void GetPets_ShouldReturnAllPets()
            {
                var expectedPets = new List<PetEntity>
                {
                    new PetEntity { PetId = 1, Name = "Buddy", Species = "Dog", Age = 5 },
                    new PetEntity { PetId = 2, Name = "Mittens", Species = "Cat", Age = 3 }
                };
                mockPetDataProvider.Setup(dp => dp.GetAllPetEntities()).Returns(expectedPets);

                var result = petService.GetPets();

                Assert.That(result, Is.Not.Null);
                Assert.That(result.Count, Is.EqualTo(2));
                mockPetDataProvider.Verify(dp => dp.GetAllPetEntities(), Times.Once);
            }

            [Test]
            public void GetPetById_ShouldReturnPet_WhenIdExists()
            {
                int petId = 1;
                var expectedPet = new PetEntity { PetId = 1, Name = "Buddy", Species = "Dog", Age = 5 };
                mockPetDataProvider.Setup(dp => dp.GetPetById(petId)).Returns(expectedPet);

                var result = petService.GetPetById(petId);

                Assert.That(result, Is.Not.Null);
                Assert.That(result.Name, Is.EqualTo("Buddy"));
                mockPetDataProvider.Verify(dp => dp.GetPetById(petId), Times.Once);
            }

            [Test]
            public void AddPet_ShouldCallDataProviderAddMethod()
            {
                var newPet = new PetEntity { PetId = 3, Name = "Goldie", Species = "Fish", Age = 1 };

                petService.AddPet(newPet);

                mockPetDataProvider.Verify(dp => dp.AddPet(newPet), Times.Once);
            }

            [Test]
            public void RemovePet_ShouldCallDataProviderRemoveMethod()
            {
                int petId = 1;

                petService.RemovePet(petId);

                mockPetDataProvider.Verify(dp => dp.RemovePet(petId), Times.Once);
            }

            [Test]
            public void SavePetChanges_ShouldCallDataProviderSaveMethod()
            {
                petService.SavePetChanges();

                mockPetDataProvider.Verify(dp => dp.SavePetChanges(), Times.Once);
            }
        }

        [TestFixture]
        public class FoodServiceTest
        {
            private Mock<IFoodDataProvider> mockFoodDataProvider;
            private FoodService foodService;

            [SetUp]
            public void Setup()
            {
                mockFoodDataProvider = new Mock<IFoodDataProvider>();
                foodService = new FoodService(mockFoodDataProvider.Object);
            }

            [Test]
            public void AddFood_ShouldCallDataProviderAddMethod()
            {
                var newFood = new FoodEntity { FoodId = 1, Name = "Kibble", UnitOfMeasurement = "kg", Quantity = 10.0f };

                foodService.AddFood(newFood);

                mockFoodDataProvider.Verify(dp => dp.AddFoodEntity(newFood), Times.Once);
            }

            [Test]
            public void GetAllFoods_ShouldReturnListOfFoods()
            {
                var expectedFoods = new List<FoodEntity>
                {
                    new FoodEntity { FoodId = 1, Name = "Kibble", UnitOfMeasurement = "kg", Quantity = 10.0f },
                    new FoodEntity { FoodId = 2, Name = "Vegetables", UnitOfMeasurement = "kg", Quantity = 5.0f }
                };
                mockFoodDataProvider.Setup(dp => dp.GetAllFoodEntities()).Returns(expectedFoods);

                var result = foodService.GetAllFoods();

                Assert.That(result, Is.Not.Null);
                Assert.That(result.Count, Is.EqualTo(2));
                Assert.That(result[0].Name, Is.EqualTo("Kibble"));
                mockFoodDataProvider.Verify(dp => dp.GetAllFoodEntities(), Times.Once);
            }

            [Test]
            public void GetFoodById_ShouldReturnFood_WhenIdExists()
            {
                int foodId = 1;
                var expectedFood = new FoodEntity { FoodId = 1, Name = "Kibble", UnitOfMeasurement = "kg", Quantity = 10.0f };
                mockFoodDataProvider.Setup(dp => dp.GetFoodEntityById(foodId)).Returns(expectedFood);

                var result = foodService.GetFoodById(foodId);

                Assert.That(result, Is.Not.Null);
                Assert.That(result.Name, Is.EqualTo("Kibble"));
                mockFoodDataProvider.Verify(dp => dp.GetFoodEntityById(foodId), Times.Once);
            }

            [Test]
            public void RemoveFood_ShouldCallDataProviderRemoveMethod()
            {
                int foodId = 1;

                foodService.RemoveFood(foodId);

                mockFoodDataProvider.Verify(dp => dp.RemoveFoodEntity(foodId), Times.Once);
            }

            [Test]
            public void SaveFoodChanges_ShouldCallDataProviderSaveMethod()
            {
                foodService.SaveFoodChanges();

                mockFoodDataProvider.Verify(dp => dp.SaveFoodChanges(), Times.Once);
            }
        }

        [TestFixture]
        public class ActivityServiceTest
        {
            private Mock<IActivityDataProvider> mockActivityDataProvider;
            private ActivityService activityService;

            [SetUp]
            public void Setup()
            {
                mockActivityDataProvider = new Mock<IActivityDataProvider>();
                activityService = new ActivityService(mockActivityDataProvider.Object);
            }

            [Test]
            public void AddActivity_ShouldCallDataProviderAddMethod()
            {
                var newActivity = new ActivityEntity
                {
                    ActivityId = 1,
                    Type = "Feeding",
                    Date = DateTime.Now,
                    Comments = "Fed the dog",
                    FoodEntityFK = 1,
                    PetEntityFK = 1
                };

                activityService.AddActivity(newActivity);

                mockActivityDataProvider.Verify(dp => dp.AddActivityEntity(newActivity), Times.Once);
            }

            [Test]
            public void GetActivitiesByType_ShouldReturnListOfActivities_WhenTypeMatches()
            {
                string type = "Walking";
                var expectedActivities = new List<ActivityEntity>
                {
                    new ActivityEntity { ActivityId = 1, Type = "Walking", Date = DateTime.Now, Comments = "Morning walk" },
                    new ActivityEntity { ActivityId = 2, Type = "Walking", Date = DateTime.Now, Comments = "Evening walk" }
                };
                mockActivityDataProvider.Setup(dp => dp.GetActivitiesByType(type)).Returns(expectedActivities);

                var result = activityService.GetActivitiesByType(type);

                Assert.That(result, Is.Not.Null);
                Assert.That(result.Count, Is.EqualTo(2));
                Assert.That(result.All(a => a.Type == "Walking"));
                mockActivityDataProvider.Verify(dp => dp.GetActivitiesByType(type), Times.Once);
            }

            [Test]
            public void GetActivityById_ShouldReturnActivity_WhenIdExists()
            {
                int activityId = 1;
                var expectedActivity = new ActivityEntity
                {
                    ActivityId = 1,
                    Type = "Feeding",
                    Date = DateTime.Now,
                    Comments = "Fed the cat"
                };
                mockActivityDataProvider.Setup(dp => dp.GetActivityEntityById(activityId)).Returns(expectedActivity);

                var result = activityService.GetActivityById(activityId);

                Assert.That(result, Is.Not.Null);
                Assert.That(result.Type, Is.EqualTo("Feeding"));
                mockActivityDataProvider.Verify(dp => dp.GetActivityEntityById(activityId), Times.Once);
            }

            [Test]
            public void GetAllActivities_ShouldReturnAllActivities()
            {
                var expectedActivities = new List<ActivityEntity>
                {
                    new ActivityEntity { ActivityId = 1, Type = "Feeding", Date = DateTime.Now },
                    new ActivityEntity { ActivityId = 2, Type = "Walking", Date = DateTime.Now }
                };
                mockActivityDataProvider.Setup(dp => dp.GetAllActivityEntities()).Returns(expectedActivities);

                var result = activityService.GetAllActivities();

                Assert.That(result, Is.Not.Null);
                Assert.That(result.Count, Is.EqualTo(2));
                mockActivityDataProvider.Verify(dp => dp.GetAllActivityEntities(), Times.Once);
            }

            [Test]
            public void RemoveActivity_ShouldCallDataProviderRemoveMethod()
            {
                int activityId = 1;

                activityService.RemoveActivity(activityId);

                mockActivityDataProvider.Verify(dp => dp.RemoveActivityEntity(activityId), Times.Once);
            }

            [Test]
            public void SaveActivityChanges_ShouldCallDataProviderSaveMethod()
            {
                activityService.SaveActivityChanges();

                mockActivityDataProvider.Verify(dp => dp.SaveActivityChanges(), Times.Once);
            }

            [Test]
            public void GetAllActivitiesOrderByDateAscending_ShouldReturnActivitiesInAscendingOrderOfDate()
            {
                var activities = new List<ActivityEntity>
                {
                    new ActivityEntity { ActivityId = 2, Type = "Walking", Date = DateTime.Now.AddDays(1) },
                    new ActivityEntity { ActivityId = 1, Type = "Feeding", Date = DateTime.Now }
                };
                mockActivityDataProvider.Setup(dp => dp.GetAllActivityEntities()).Returns(activities);

                var result = activityService.GetAllActivitiesOrderByDateAscending();

                Assert.That(result, Is.Not.Null);
                Assert.That(result.First().Date, Is.LessThan(result.Last().Date));
                mockActivityDataProvider.Verify(dp => dp.GetAllActivityEntities(), Times.Once);
            }

            [Test]
            public void GetAllActivityEntitiesOrderByTypeAscending_ShouldReturnActivitiesInAlphabeticalOrderOfType()
            {
                var activities = new List<ActivityEntity>
                {
                    new ActivityEntity { ActivityId = 2, Type = "Walking", Date = DateTime.Now },
                    new ActivityEntity { ActivityId = 1, Type = "Feeding", Date = DateTime.Now }
                };
                mockActivityDataProvider.Setup(dp => dp.GetAllActivityEntities()).Returns(activities);

                var result = activityService.GetAllActivityEntitiesOrderByTypeAscending();

                Assert.That(result, Is.Not.Null);
                Assert.That(result.First().Type, Is.EqualTo("Feeding"));
                Assert.That(result.Last().Type, Is.EqualTo("Walking"));
                mockActivityDataProvider.Verify(dp => dp.GetAllActivityEntities(), Times.Once);
            }

            [Test]
            public void GetAllActivityOfSpecificPet_ShouldReturnActivitiesOfGivenPet()
            {
                int petId = 1;
                var activities = new List<ActivityEntity>
                {
                    new ActivityEntity { ActivityId = 1, PetEntityFK = 1, Type = "Feeding", Date = DateTime.Now },
                    new ActivityEntity { ActivityId = 2, PetEntityFK = 2, Type = "Walking", Date = DateTime.Now }
                };
                mockActivityDataProvider.Setup(dp => dp.GetAllActivityEntities()).Returns(activities);

                var result = activityService.GetAllActivityOfSpecificPet(petId);

                Assert.That(result, Is.Not.Null);
                Assert.That(result.Count, Is.EqualTo(1));
                Assert.That(result.First().PetEntityFK, Is.EqualTo(petId));
                mockActivityDataProvider.Verify(dp => dp.GetAllActivityEntities(), Times.Once);
            }

            [Test]
            public void GetAllActivityOfSpecificFood_ShouldReturnActivitiesOfGivenFood()
            {
                int foodId = 1;
                var activities = new List<ActivityEntity>
                {
                    new ActivityEntity { ActivityId = 1, PetEntityFK = 1, FoodEntityFK = 1, Type = "Feeding", Date = DateTime.Now },
                    new ActivityEntity { ActivityId = 2, PetEntityFK = 2, FoodEntityFK= 2,Type = "Feeding", Date = DateTime.Now }
                };
                mockActivityDataProvider.Setup(dp => dp.GetAllActivityEntities()).Returns(activities);

                var result = activityService.GetAllActivityOfSpecificFood(foodId);

                Assert.That(result, Is.Not.Null);
                Assert.That(result.Count, Is.EqualTo(1));
                Assert.That(result.First().PetEntityFK, Is.EqualTo(foodId));
                mockActivityDataProvider.Verify(dp => dp.GetAllActivityEntities(), Times.Once);
            }
        }
    }
}
