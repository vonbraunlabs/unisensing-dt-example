using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using VBL.DigitalTwin.Api.Exceptions;
using VBL.DigitalTwin.Api.Models;

namespace VBL.DigitalTwin.Api.Services;

public class EventApiService(HttpClient httpClient, IConfiguration config, IOptions<RemoteServicesOptions> options) : IEventApiService
{
    private readonly RemoteServicesOptions _remoteServicesOptions = options.Value;
    public async Task<string> SendEventAsync(object payload)
{
    var accessToken = await GetAccessTokenAsync();

    var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

    var request = new HttpRequestMessage(HttpMethod.Post, _remoteServicesOptions.EventUrl)
    {
        Content = content
    };

    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

    try
    {
        var response = await httpClient.SendAsync(request);

        // Se a resposta NÃO for sucesso
        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync();

            try
            {
                var apiError = JsonSerializer.Deserialize<ApiErrorResponse>(errorBody, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                // lança exceção customizada para propagar o erro detalhado
                throw new EventApiBadRequestException(
                    apiError?.Title ?? "Erro ao enviar evento",
                    apiError?.Detail ?? errorBody,
                    (int)response.StatusCode
                );
            }
            catch (JsonException)
            {
                // se não conseguir deserializar, repassa o conteúdo cru
                throw new EventApiBadRequestException("Erro desconhecido", errorBody, (int)response.StatusCode);
            }
        }

        await using var stream = await response.Content.ReadAsStreamAsync();

        var eventResponse = await JsonSerializer.DeserializeAsync<EventResponse>(
            stream,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        ) ?? throw new InvalidDataException("Resposta vazia");

        return eventResponse.Id;
    }
    catch (HttpRequestException ex)
    {
        throw new EventApiUnavailableException("API de destino está indisponível.", ex);
    }
    catch (TaskCanceledException ex)
    {
        throw new EventApiUnavailableException("A requisição para a API de destino expirou.", ex);
    }
}
    
    private async Task<string> GetAccessTokenAsync()
    {
        

        var form = new Dictionary<string, string>
        {
            ["grant_type"] = "client_credentials",
            ["client_id"] = _remoteServicesOptions.ClientId,
            ["client_secret"] = _remoteServicesOptions.ClientSecret
        };

        var tokenRequest = new HttpRequestMessage(HttpMethod.Post, _remoteServicesOptions.TokenEndpoint)
        {
            Content = new FormUrlEncodedContent(form)
        };

        var tokenResponse = await httpClient.SendAsync(tokenRequest);
        tokenResponse.EnsureSuccessStatusCode();

        var responseBody = await tokenResponse.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(responseBody);
        return doc.RootElement.GetProperty("access_token").GetString()!;
    }
}

public interface IEventApiService
{
    Task<string> SendEventAsync(object payload);
}