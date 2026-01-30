using System;
using System.Collections.Generic;

namespace OnlineSMS.Models;

public partial class Friend
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public int? FriendUserId { get; set; }

    public DateTime? AddedAt { get; set; }

    public virtual User? FriendUser { get; set; }

    public virtual User? User { get; set; }
}
