namespace OrganizationalSurveyAPI.Classes;

public partial class OrgSurvey
{
    public string OrgName { get; set; } = null!;

    public string OrgSurveyName { get; set; } = null!;

    public string? OrgSurveyDesc { get; set; }

    public int Id { get; set; }
}
