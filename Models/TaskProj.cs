using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class TaskProj
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id{get;set;}
    [Required]
    [StringLength(100)]
    public string? Title{get; set;}
    public string? Description{get;set;}

    public DateTime? DueDate{get;set;}

     [Required]
    public bool IsCompleted{get;set;} = false;
     [Required]
     [ForeignKey("Project")]
    public int ProjectId{get;set;}
     [Required]
     [ForeignKey("User")]
    public int AssignedUserId{get;set;}

    public User? User{get;set;}
    public Project? Project { get; set; }
}