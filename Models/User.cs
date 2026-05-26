using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class User
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id{get;set;}
    [Required]
    public string? Name{get;set;}

    public ICollection<Project>? OwnedProjects{get;set;}
    public ICollection<TaskProj>? AssignedTasks{get;set;}


}