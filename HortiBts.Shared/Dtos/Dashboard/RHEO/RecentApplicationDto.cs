using System;

namespace HortiBts.Shared.Dtos.Dashboard.RHEO;

public class RecentApplicationDto
{
    public int ApplicationId { get; set; }
    public string FarmerName { get; set; } = string.Empty;
    public string VillageName { get; set; } = string.Empty;
    public string SchemeName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string Status { get; set; } = string.Empty;
}
