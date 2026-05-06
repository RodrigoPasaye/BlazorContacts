using Blazor.Contacts.Shared;
using System.Net.Http.Json;

namespace Blazor.Contacts.Services
{
    public class ContactService : IContactService
    {
        private readonly HttpClient _httpClient;

        public ContactService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task DeleteContact(int id)
        {
            await _httpClient.DeleteAsync($"api/Contacts/{id}");
        }

        public async Task<IEnumerable<Contact>> GetAllContacts()
        {
            return await _httpClient.GetFromJsonAsync<IEnumerable<Contact>>("api/Contacts");
        }

        public async Task<Contact> GetContactById(int id)
        {
            return await _httpClient.GetFromJsonAsync<Contact>($"api/Contacts/{id}");
        }

        public async Task SaveContact(Contact contact)
        {
            if (contact.Id == 0)
                await _httpClient.PostAsJsonAsync<Contact>($"api/Contacts", contact);
            else
                await _httpClient.PutAsJsonAsync<Contact>($"api/Contacts/{contact.Id}", contact);
        }
    }
}
