using System.Net.Http.Json;
using System.Text.Json;
using _1ceGra4peWPF.Models;
using System.Net.Http;
namespace _1ceGra4peWPF.Services;
public sealed class ApiClient
{
    public const string BaseUrl = "http://localhost:5125";
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(15) };
    private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };
    private static async Task<T> Get<T>(string action)
    {
        using var response = await Http.GetAsync($"{BaseUrl}/api/selectapi/{action}");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>(Options) ?? throw new InvalidOperationException($"Empty API response: {action}");
    }
    public Task<List<Person>> GetPeopleAsync() => Get<List<Person>>("SelectAllPersons");
    public Task<List<Song>> GetSongsAsync() => Get<List<Song>>("SelectAllSongs");
    public Task<List<SongLine>> GetSongLinesAsync() => Get<List<SongLine>>("SelectAllSongLines");
    public Task<List<ChordEvent>> GetChordEventsAsync() => Get<List<ChordEvent>>("SelectAllChordEvents");
    public async Task<bool> RegisterAsync(Person person)
    {
        using var response = await Http.PostAsJsonAsync($"{BaseUrl}/api/selectapi/InsertAPerson", person);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<int>()) > 0;
    }
}
