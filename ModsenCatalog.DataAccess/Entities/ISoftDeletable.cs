namespace ModsenCatalog.DataAccess.Entities;

public interface ISoftDeletable
{
    bool IsDeleted { get; set; }
}