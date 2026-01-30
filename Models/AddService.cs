using System;
using System.Collections.Generic;

namespace OnlineSMS.Models;

public partial class AddService
{
    public int ServiceId { get; set; }

    public string ServiceName { get; set; } = null!;

    public string ServiceDescription { get; set; } = null!;

    public decimal ServicePrice { get; set; }
}
