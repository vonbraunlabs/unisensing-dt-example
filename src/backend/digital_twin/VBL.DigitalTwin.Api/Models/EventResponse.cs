namespace VBL.DigitalTwin.Api.Models;

using System.Text.Json.Serialization;

public record EventResponse(
    [property: JsonPropertyName("id")]     string Id,
    [property: JsonPropertyName("status")] string Status);