using MongoDB.Driver;
using StackExchange.Redis;
using System;
using System.Threading.Tasks;

namespace UserSessionManager
{
    public class SessionManager : IDisposable
    {
        private readonly IMongoCollection<User> _usersCollection;
        private readonly IDatabase _redisCache;
        private readonly ConnectionMultiplexer _redisConnection;

        public SessionManager(string mongoConnectionString, string mongoDatabaseName, string redisConnectionString)
        {
            // MongoDB Connection
            var client = new MongoClient(mongoConnectionString);
            var database = client.GetDatabase(mongoDatabaseName);
            _usersCollection = database.GetCollection<User>("users");

            // Redis Connection
            _redisConnection = ConnectionMultiplexer.Connect(redisConnectionString);
            _redisCache = _redisConnection.GetDatabase();
        }

        public async Task<User> GetUserProfile(string userId)
        {
            try
            {
                // 1. Verificar se os dados do usuário estão em cache (Redis)
                var cachedUser = await _redisCache.StringGetAsync(userId);
                if (!string.IsNullOrEmpty(cachedUser))
                {
                    Console.WriteLine("Usuário encontrado no cache Redis.");
                    return System.Text.Json.JsonSerializer.Deserialize<User>(cachedUser);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao acessar Redis: {ex.Message}");
                // Log the exception for debugging purposes
            }

            try
            {
                // 2. Se não estiverem, buscar no MongoDB
                Console.WriteLine("Usuário não encontrado no cache. Buscando no MongoDB...");
                var user = await _usersCollection.Find(u => u.Id == userId).FirstOrDefaultAsync();

                if (user != null)
                {
                    // 3. Armazenar no Redis por 15 minutos
                    Console.WriteLine("Usuário encontrado no MongoDB. Armazenando no Redis...");
                    try
                    {
                        await _redisCache.StringSetAsync(userId, System.Text.Json.JsonSerializer.Serialize(user), TimeSpan.FromMinutes(15));
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Erro ao salvar no Redis: {ex.Message}");
                        // Log the exception for debugging purposes
                    }
                }
                else
                {
                    Console.WriteLine("Usuário não encontrado no MongoDB.");
                }

                // 4. Retornar os dados do usuário
                return user;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao acessar MongoDB: {ex.Message}");
                // Log the exception for debugging purposes
                return null; // Or throw a custom exception
            }
        }

        public void Dispose()
        {
            if (_redisConnection != null)
            {
                _redisConnection.Dispose();
            }
        }
    }
}

