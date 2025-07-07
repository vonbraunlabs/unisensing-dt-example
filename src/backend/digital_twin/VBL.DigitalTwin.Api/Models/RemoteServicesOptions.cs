using System.ComponentModel.DataAnnotations;

namespace VBL.DigitalTwin.Api.Models;

public class RemoteServicesOptions
{
    [Required]
    public string EventUrl { get; set; } = null!;

    [Required]
    public string TokenEndpoint { get; set; } = null!;

    [Required]
    public string ClientId { get; set; } = null!;

    [Required]
    public string ClientSecret { get; set; } = null!;
}