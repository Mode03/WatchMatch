using Microsoft.AspNetCore.Identity;

namespace WatchMatch.Api.Entities;

public class ApplicationUser : IdentityUser<Guid>
{
    public string DisplayName { get; set; } = string.Empty;

    public ICollection<MovieGroup> CreatedGroups { get; set; } = new List<MovieGroup>();

    public ICollection<GroupMember> GroupMemberships { get; set; } = new List<GroupMember>();

    public ICollection<Vote> Votes { get; set; } = new List<Vote>();
}
