using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace TravailPr2.Services
{
    public class ApiService
    {
        private readonly HttpClient _client = new HttpClient();

        public async Task<List<UtilisateurAPI>> ObtenirUtilisateursAsync()
        {
            var response = await _client.GetStringAsync("https://dummyjson.com/users?limit=10");
            var doc = JsonDocument.Parse(response);
            var users = doc.RootElement.GetProperty("users");

            var liste = new List<UtilisateurAPI>();
            foreach (var u in users.EnumerateArray())
            {
                liste.Add(new UtilisateurAPI
                {
                    Id = u.GetProperty("id").GetInt32(),
                    FirstName = u.GetProperty("firstName").GetString() ?? "",
                    LastName = u.GetProperty("lastName").GetString() ?? "",
                    Username = u.GetProperty("username").GetString() ?? ""
                });
            }
            return liste;
        }

    }

    public class UtilisateurAPI
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Username { get; set; } = "";

        public string NomComplet => $"{FirstName} {LastName}";
    }
}
