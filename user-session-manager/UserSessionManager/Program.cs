using System;
using System.Threading.Tasks;

namespace UserSessionManager
{
    class Program
    {
        static async Task Main(string[] args)
        {
            // Substitua com suas strings de conexão reais
            string mongoConnectionString = "mongodb://localhost:27017";
            string mongoDatabaseName = "userdb";
            string redisConnectionString = "localhost:6379";

            using (var sessionManager = new SessionManager(mongoConnectionString, mongoDatabaseName, redisConnectionString))
            {
                // Exemplo de uso:
                string userIdToSearch = "60c72b2f9b1e8c001f8e4d7a"; // Substitua por um ID de usuário real ou fictício

                Console.WriteLine($"Buscando usuário com ID: {userIdToSearch}");
                var user = await sessionManager.GetUserProfile(userIdToSearch);

                if (user != null)
                {
                    Console.WriteLine($"Usuário encontrado: {user.Nome}, Email: {user.Email}, Último Acesso: {user.UltimoAcesso}");
                }
                else
                {
                    Console.WriteLine("Usuário não encontrado.");
                }

                // Tentar buscar novamente para demonstrar o cache
                Console.WriteLine($"\nBuscando usuário com ID novamente (deve vir do cache): {userIdToSearch}");
                user = await sessionManager.GetUserProfile(userIdToSearch);

                if (user != null)
                {
                    Console.WriteLine($"Usuário encontrado: {user.Nome}, Email: {user.Email}, Último Acesso: {user.UltimoAcesso}");
                }
                else
                {
                    Console.WriteLine("Usuário não encontrado.");
                }
            }

            Console.WriteLine("Pressione qualquer tecla para sair...");
            Console.ReadKey();
        }
    }
}
