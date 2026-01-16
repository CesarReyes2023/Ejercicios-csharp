using System.ComponentModel.DataAnnotations;

public class Users
{
    [Key]
    public int UserID { get; set; }
    [Required]
    public string UserName { get; set; }
    [Required]
    public string UserEmail { get; set; }
}
