using BL.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Net.Http;

namespace BL.Services
{
    public class UserServices
    {
        private readonly HttpClient _httpClient;

        public UserServices(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<UserListModel>> GetAllUserAsync()
        {
            List<UserListModel> list = new List<UserListModel>();
            HttpResponseMessage response = await _httpClient.GetAsync("GetUsers");
            string apiResponse = await response.Content.ReadAsStringAsync();

            list = JsonConvert.DeserializeObject<List<UserListModel>>(apiResponse).Select(
                u => new UserListModel
                {
                    Id = u.Id,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    UserName = u.UserName,
                    Password = u.Password
                }).ToList();

            return list;
        }

        public async Task<UserListModel> GetUserByIdAsync(int id)
        {
            UserListModel user = new UserListModel();
            HttpResponseMessage response = await _httpClient.GetAsync($"GetUserById/{id}");
            string apiResponse = await response.Content.ReadAsStringAsync();
            user = JsonConvert.DeserializeObject<UserListModel>(apiResponse);
            return user;
        }

        public async Task<bool> CreateUserAsync(UserListModel user)
        {
            var json = JsonConvert.SerializeObject(user);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = await _httpClient.PostAsync("CreateUser", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateUserAsync(UserListModel user)
        {
            var json = JsonConvert.SerializeObject(user);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = await _httpClient.PutAsync("UpdateUser", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteUserAsync(int Id)
        {
            HttpResponseMessage response = await _httpClient.DeleteAsync($"DeleteUser/{Id}");
            return response.IsSuccessStatusCode;
        }
    }
}
