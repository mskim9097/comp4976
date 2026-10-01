using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MvcRocks.Models.NW;

public partial class Category
{
    public int CategoryId { get; set; }

    [MaxLength(15)]
    [Display(Name = "Name")]
    public string CategoryName { get; set; } = null!;

    [Required(ErrorMessage = "{0} is DEFINATELY required.")]
    [Display(Name = "Detail")]
    [RegularExpression(@"^[a-zA-Z0-9 ]+$", ErrorMessage = "{0} can only contain letters, numbers, and spaces.")]
    public string? Description { get; set; }

    public byte[]? Picture { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
