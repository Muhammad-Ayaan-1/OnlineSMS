using System;
using System.Collections.Generic;

namespace OnlineSMS.Models;

public partial class ServiceProduct
{
    public int ProductId { get; set; }

    public string ServiceTitle { get; set; } = null!;

    public string ServiceName { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string? ReferenceLink { get; set; }
}
