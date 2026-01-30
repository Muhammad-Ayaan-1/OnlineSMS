using System;
using System.Collections.Generic;

namespace OnlineSMS.Models;

public partial class FriendRequest
{
    public int Id { get; set; }

    public int? SenderId { get; set; }

    public int? ReceiverId { get; set; }

    public bool? Status { get; set; }

    public DateTime? RequestedAt { get; set; }

    public virtual User? Receiver { get; set; }

    public virtual User? Sender { get; set; }
}
