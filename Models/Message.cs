using System;
using System.Collections.Generic;

namespace OnlineSMS.Models;

public partial class Message
{
    public int MessageId { get; set; }

    public int SenderId { get; set; }

    public int ReceiverId { get; set; }

    public string Text { get; set; } = null!;

    public bool IsFriend { get; set; }

    public DateTime SentAt { get; set; }

    public virtual User Sender { get; set; } = null!;
}
