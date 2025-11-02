using System;
using System.Collections.Generic;
using System.Numerics;

namespace db_proj.Entity.Models;

public partial class IpInfo
{
    public int Id { get; set; }

    public string Network { get; set; } = null!;

    public string ContinentCode { get; set; } = null!;

    public string Continent { get; set; } = null!;

    public string CountryCode { get; set; } = null!;

    public string Country { get; set; } = null!;

    public string? StateCode { get; set; }

    public string? State { get; set; }

    public string? City { get; set; }


    public decimal? IpStart { get; set; }
    public decimal? IpEnd { get; set; }
    public int? IpVersion { get; set; }
}
