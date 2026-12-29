using POC.Ajax.Enums;
using System.ComponentModel.DataAnnotations;

namespace POC.Ajax.Models.Customer;

public class CustomerViewModel
{
    public long Id { get; set; }

    [Required]
    public string Name { get; set; }

    [Required]
    public DateTime? Birth { get; set; }

    [Required]
    [EnumDataType(typeof(Gender))]
    public Gender? Gender { get; set; }
}