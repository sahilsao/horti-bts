using System;

namespace HortiBts.Shared.Dtos.Dashboard.RHEO;

public class ApplicationStatusDto
{
    public int Total { get; set; }
    public int Approved { get; set; }
    public int Rejected { get; set; }
    public int Pending { get; set; }
}
