using System;
using System.Collections.Generic;

namespace ReportsManagement.Models;

public partial class Report
{
    public int Id { get; set; }

    public DateTime InstallationDate { get; set; }

    public string DeviceEquipmentName { get; set; } = null!;

    public string? ManufacturerSno { get; set; }

    public string? ManufacturerName { get; set; }

    public string? Model { get; set; }

    public string ClientName { get; set; } = null!;

    public string? ClientAddress { get; set; }

    public string? ClientContact { get; set; }

    public DateTime WarrantyEndDate { get; set; }

    public int? Ppm { get; set; }

    public string? Ppmschedule { get; set; }

    public byte[]? FileInstallationReports { get; set; }

    public byte[]? FilePpmreports { get; set; }

    public byte[]? FileServiceReports { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int UserId { get; set; }

    public virtual User User { get; set; } = null!;
}
