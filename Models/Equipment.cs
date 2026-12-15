using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagerApp.Models;

public class Equipment
{
    public int Id { get; set; }

    [Required, Display(Name = "Item name")]
    public string ItemName { get; set; } = string.Empty;

    [Required]
    public string Category { get; set; } = string.Empty;

    [Precision(18, 2)]
    [Range(typeof(decimal), "1", "500000")]
    public decimal Price { get; set; }
}
