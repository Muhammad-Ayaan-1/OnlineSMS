using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineSMS.Models;

public partial class User
{
    public int UserId { get; set; }

    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Mobile { get; set; } = null!;

    public string? Gender { get; set; }

    public DateOnly? Dob { get; set; }

    public string? Address { get; set; }

    public string? MaritalStatus { get; set; }

    public string? Hobbies { get; set; }

    public string? Likes { get; set; }

    public string? Dislikes { get; set; }

    public string? Cuisines { get; set; }

    public string? Sports { get; set; }

    public string? Image { get; set; }

    public string? Qualification { get; set; }

    public string? School { get; set; }

    public string? College { get; set; }

    public string? WorkStatus { get; set; }

    public string? Organization { get; set; }

    public string? Designation { get; set; }

    [NotMapped]
    public IFormFile ImageFile { get; set; }

    public virtual ICollection<Friend> FriendFriendUsers { get; set; } = new List<Friend>();

    public virtual ICollection<FriendRequest> FriendRequestReceivers { get; set; } = new List<FriendRequest>();

    public virtual ICollection<FriendRequest> FriendRequestSenders { get; set; } = new List<FriendRequest>();

    public virtual ICollection<Friend> FriendUsers { get; set; } = new List<Friend>();

    public virtual ICollection<MessageLimit> MessageLimits { get; set; } = new List<MessageLimit>();

    public virtual ICollection<Message> Messages { get; set; } = new List<Message>();
}
