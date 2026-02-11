using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrganizationalSurveyAPI.Classes;
using OrganizationalSurveyAPI.Database;
using OrganizationalSurveyAPI.DTO;

namespace OrganizationalSurveyAPI.Controllers;

[ApiController]
[Route("api")]
public class OrganizationalSurveyAPIController(SurveyManagementContext surveyManagementContext) : ControllerBase
{
    private readonly SurveyManagementContext _surveyManagementContext = surveyManagementContext;

    [HttpPost("checkregisteredsurvey")]
    public async Task<IActionResult> CheckRegisteredSurvey(SurveyRegistrationCheckRequest request)
    {
        try
        {
            OrgSurvey? survey = await _surveyManagementContext.OrgSurveys.SingleOrDefaultAsync(os => 
                    os.OrgName == request.OrgName && os.OrgSurveyName == request.SurveyName);

            if (survey is not null)
                return Ok(survey);

            else
                return NotFound(request);
        }
        catch(Exception)
        {
            return Problem();
        }
    }
}
