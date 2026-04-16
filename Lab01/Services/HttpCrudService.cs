using System.Net.Http.Json;

namespace Lab01.Services;

public abstract class HttpCrudService<T> : IService<T>
{
    private readonly HttpClient _httpClient;
    private readonly string _endpoint;

    protected HttpCrudService(HttpClient httpClient, string endpoint)
    {
        _httpClient = httpClient;
        _endpoint = endpoint;
    }

    public virtual async Task<IEnumerable<T>> GetAllAsync()
    {
        var result = await _httpClient.GetFromJsonAsync<IEnumerable<T>>(_endpoint);
        return result ?? [];
    }

    public virtual Task<T?> GetByIdAsync(int id) =>
        _httpClient.GetFromJsonAsync<T>($"{_endpoint}/{id}");

    public virtual async Task<T?> CreateAsync(T item)
    {
        var response = await _httpClient.PostAsJsonAsync(_endpoint, item);
        if (!response.IsSuccessStatusCode)
        {
            return default;
        }

        return await response.Content.ReadFromJsonAsync<T>();
    }

    public virtual async Task<bool> UpdateAsync(int id, T item)
    {
        var response = await _httpClient.PutAsJsonAsync($"{_endpoint}/{id}", item);
        return response.IsSuccessStatusCode;
    }

    public virtual async Task<bool> DeleteAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"{_endpoint}/{id}");
        return response.IsSuccessStatusCode;
    }
}
