using System;

public class APWCSAccidentDetailsDto
{
    // Form fields
    public string CauseOfClaim { get; set; }
    public string TypeOfAccident { get; set; }
    public string BodyPartInjured { get; set; }
    public string AccidentDetails { get; set; }
    public string NormalWorkingHoursFrom { get; set; }
    public string NormalWorkingHoursTo { get; set; }
    public string OvertimeHoursFrom { get; set; }
    public string OvertimeHoursTo { get; set; }
    public string PlaceOfOccurrence { get; set; }
    public string AgencyOfAccident { get; set; }
    public string UnsafeFactor { get; set; }
    public string NatureOfInjury { get; set; }
    public bool WasActionInlineWithOrders { get; set; }

    // Properties from session (make them nullable)
    public DateTime? DateOfAccident { get; set; }
    public string TimeOfAccident { get; set; }
    public string SalaryCurrency { get; set; }
    public string Occupation { get; set; }
    public string Region { get; set; }
    public decimal? BasicMonthlyEarnings { get; set; }
    public bool? InjuredBefore { get; set; }
}