using System;
using System.Collections.Generic;

namespace OnlineSMS.Models;

public partial class MessageLimit
{
    public int LimitId { get; set; }

    public int UserId { get; set; }

    public string ReceiverMobile { get; set; } = null!;

    public int SentCount { get; set; }

    public DateOnly MessageDate { get; set; }

    public virtual User User { get; set; } = null!;
}
