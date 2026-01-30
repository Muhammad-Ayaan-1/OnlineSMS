using System;
using System.Collections.Generic;

namespace OnlineSMS.Models;

public partial class Payment
{
    public int PaymentId { get; set; }

    public int UserId { get; set; }

    public int ServiceId { get; set; }

    public string PaymentMode { get; set; } = null!;

    public DateTime PaymentDate { get; set; }
}
