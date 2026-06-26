namespace ModsenCatalog.Business.Events.Models
{
    public record UserRoleChangedEvent(string Username, string OldRole, string NewRole);
}
