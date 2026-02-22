using Newtonsoft.Json;
using DonutSystemsApi_test.Models;
using NuGet.Common;

namespace DonutSystemsApi_test.Services
{
    public class JsonFileService
    {
        
        // додати остальну логіку з донатами та зборами
        private readonly string _usersFilePath = "users.json";
        private readonly string _tokensFilePath = "tokens.json";
        private readonly string _collectionFilePath = "collection.json";
        
        // створення прототипу БД з інфо по юзерам
        public List<UserData> GetUserData()
        {
            if(!File.Exists(_usersFilePath))
            {
                return new List<UserData>();
            }

            var jsonData = File.ReadAllText(_usersFilePath);
            return JsonConvert.DeserializeObject<List<UserData>>(jsonData) ?? new List<UserData>();
        }

        public void SaveUserData(List<UserData> userDatas)
        {
            var jsonData = JsonConvert.SerializeObject(userDatas, Formatting.Indented);
            File.WriteAllText(_usersFilePath, jsonData);
        }

        public UserData AddOrUpdateUserData(AuthUser googleUser)
        {
            var users = GetUserData(); // Завантажуємо всіх юзерів з JSON

            // Шукаємо юзера за іменем або поштою (тим, що унікальне)
            var existingUser = users.FirstOrDefault(u => u.User.Id == googleUser.Id);

            if (existingUser != null)
            {
                // Якщо знайшли — оновлюємо дані (аватарку тощо), але ЗАЛИШАЄМО старий ID
                existingUser.User.profileImage = googleUser.profileImage;
                existingUser.User.userName = googleUser.userName;
                existingUser.User.subCount = googleUser.subCount;
                SaveUserData(users);
                return existingUser;
            }
            else
            {
                // Якщо НЕ знайшли — створюємо нового і генеруємо ID ТІЛЬКИ ОДИН РАЗ
                var newUserData = new UserData
            {
                User = new AuthUser
                {
                    Id = googleUser.Id, // Генеруємо ID тільки для нового профілю
                    userName = googleUser.userName,
                    profileImage = googleUser.profileImage,
                    subCount = googleUser.subCount
                }
            };
            users.Add(newUserData);
            SaveUserData(users);
            return newUserData;
            }
        }
        // створення збору
        public List<CollectionCreate> GetCollection()
        {
            if(!File.Exists(_collectionFilePath))
            {
                return new List<CollectionCreate>();
            }

            var jsonData = File.ReadAllText(_collectionFilePath);
            return JsonConvert.DeserializeObject<List<CollectionCreate>>(jsonData);
        }


        // коли буде БД
        /*public CollectionCreate GetCollectionById(int Id)
        {
            var collection = GetCollection();
            return collection.FirstOrDefault(c => c.ID == Id);
        }*/

        public void SaveCollections(List<CollectionCreate> collections)
        {
            var jsonData = JsonConvert.SerializeObject(collections, Formatting.Indented);
            File.WriteAllText(_collectionFilePath, jsonData);
        }

        public void AddCollections(CollectionCreate collection)
        {
            var collections = GetCollection();
            collections.Add(collection);
            SaveCollections(collections);
        }

        // логіка обробки рефреш токена
        public string? GetRefreshToken(string provider = "Google")
        {
            if(!File.Exists(_tokensFilePath))
            {
                return null;
            }
            var json = File.ReadAllText(_tokensFilePath);
            if(string.IsNullOrWhiteSpace(json))
            {
                return null;
            }
            var tokens = JsonConvert.DeserializeObject<List<AuthToken>>(json) ?? new List<AuthToken>();
            
            return tokens.FirstOrDefault(t => t.Provider == provider) ?.RefreshToken;
        }

        public void SafeRefreshToken(string refreshToken, string provider = "Google")
        {
            List<AuthToken> tokens;

            if(File.Exists(_tokensFilePath))
            {
                var json = File.ReadAllText(_tokensFilePath);
                tokens = JsonConvert.DeserializeObject<List<AuthToken>>(json) ?? new List<AuthToken>();
            }
            else
            {
                tokens = new List<AuthToken>();
            }
            var existing = tokens.FirstOrDefault(t => t.Provider == provider);

            if(existing != null)
            {
                existing.RefreshToken = refreshToken;
            }
            else
            {
                tokens.Add(new AuthToken{Provider = provider, RefreshToken = refreshToken});
            }
            File.WriteAllText(_tokensFilePath, JsonConvert.SerializeObject(tokens, Formatting.Indented));
        }

        public void RemoveRefreshToken(string provider = "Google")
        {
            if(!File.Exists(_tokensFilePath))
            {
                return;
            }
            var json = File.ReadAllText(_tokensFilePath);
            var tokens = JsonConvert.DeserializeObject<List<AuthToken>>(json) ?? new List<AuthToken>();

            tokens.RemoveAll(t => t.Provider == provider);
            File.WriteAllText(_tokensFilePath, JsonConvert.SerializeObject(tokens, Formatting.Indented));
        }
    }
}