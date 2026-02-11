using System.ComponentModel.DataAnnotations;

namespace OrganizationalSurveyAPI.DTO;

public class SurveyRegistrationCheckRequest
{
    [Required]
    public string OrgName { get; set; } = default!;

    [Required]
    public string SurveyName { get; set; } = default!;
}