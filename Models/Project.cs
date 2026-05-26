using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Project
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id{get;set;}
    [Required]
    public string? Name{get;set;}
    public string? Description{get;set;}
    public DateTime CreatedAt {get;set;} = DateTime.Now;
    public DateTime? UpdatedAt{get;set;}

    [Required]
    [ForeignKey("Owner")]
    public int OwnerId{get;set;}


    public ICollection<TaskProj>? TaskProjs{get;set;}
    public User? Owner{get;set;}


}