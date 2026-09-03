using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace CMS_Business.Services
{
    public interface IMoodleService
    {
        Task<MoodleUser?> GetUserByEmailAsync(string email);
        Task<bool> SuspendUserAsync(string email, string? reason = null);
        Task<bool> UnsuspendUserAsync(string email);
    }

    public class MoodleService : IMoodleService
    {
        private readonly HttpClient _httpClient;
        private readonly string _moodleUrl;
        private readonly string _token;

        public MoodleService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _moodleUrl = configuration["Moodle:BaseUrl"] ?? "";
            _token = configuration["Moodle:Token"] ?? "";
        }

        public async Task<MoodleUser?> GetUserByEmailAsync(string email)
        {
            if (string.IsNullOrEmpty(_moodleUrl) || string.IsNullOrEmpty(_token))
                return null;

            var url = $"{_moodleUrl}/webservice/rest/server.php" +
                      $"?wstoken={_token}" +
                      $"&wsfunction=core_user_get_users_by_field" +
                      $"&field=email&values[0]={Uri.EscapeDataString(email)}" +
                      $"&moodlewsrestformat=json";

            try
            {
                var users = await _httpClient.GetFromJsonAsync<List<MoodleUser>>(url);
                return users?.FirstOrDefault();
            }
            catch
            {
                return null;
            }
        }

        // Shortname of the Moodle custom profile field (Site administration > Users > Profile fields)
        // that the local_accountstatus plugin reads to show a student why they were suspended.
        private const string SuspensionReasonFieldShortname = "suspensionreason";

        public async Task<bool> SuspendUserAsync(string email, string? reason = null)
        {
            return await UpdateUserSuspendedStatus(email, suspended: true, reason: reason);
        }

        public async Task<bool> UnsuspendUserAsync(string email)
        {
            return await UpdateUserSuspendedStatus(email, suspended: false, reason: string.Empty);
        }

        private async Task<bool> UpdateUserSuspendedStatus(string email, bool suspended, string? reason)
        {
            if (string.IsNullOrEmpty(_moodleUrl) || string.IsNullOrEmpty(_token))
                return false;

            var user = await GetUserByEmailAsync(email);
            if (user == null) return false;

            var suspendedValue = suspended ? "1" : "0";
            var url = $"{_moodleUrl}/webservice/rest/server.php" +
                      $"?wstoken={_token}" +
                      $"&wsfunction=core_user_update_users" +
                      $"&users[0][id]={user.Id}" +
                      $"&users[0][suspended]={suspendedValue}";

            if (reason != null)
            {
                url += $"&users[0][customfields][0][type]={SuspensionReasonFieldShortname}" +
                       $"&users[0][customfields][0][value]={Uri.EscapeDataString(reason)}";
            }

            url += "&moodlewsrestformat=json";

            try
            {
                var response = await _httpClient.GetAsync(url);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
    }

    public class MoodleUser
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("username")]
        public string Username { get; set; } = string.Empty;

        [JsonPropertyName("email")]
        public string Email { get; set; } = string.Empty;

        [JsonPropertyName("firstname")]
        public string Firstname { get; set; } = string.Empty;

        [JsonPropertyName("lastname")]
        public string Lastname { get; set; } = string.Empty;

        [JsonPropertyName("suspended")]
        public bool Suspended { get; set; }
    }
}
