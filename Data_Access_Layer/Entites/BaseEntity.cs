namespace Data_Access_Layer.Entites;
public class BaseEntity // Administrations Data
{
    public int Id { get; set; } // PK
    public bool IsDeleted { get; set; } // Soft Delete
    public int CreatedBy { get; set; }  // User Id
    public DateTime CreatedOn { get; set; }
    public int ModifiedBy { get; set; } // User Id
    public DateTime ModifiedOn { get; set; } 
}
