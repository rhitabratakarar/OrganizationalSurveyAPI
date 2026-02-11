using Microsoft.EntityFrameworkCore;
using OrganizationalSurveyAPI.Classes;

namespace OrganizationalSurveyAPI.Database;

public partial class SurveyManagementContext(DbContextOptions<SurveyManagementContext> options) : DbContext(options)
{
    public virtual DbSet<OrgSurvey> OrgSurveys { get; set; }
}
