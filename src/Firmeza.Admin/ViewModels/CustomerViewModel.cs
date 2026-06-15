using System.ComponentModel.DataAnnotations;

namespace Firmeza.Admin.ViewModels;

public class CustomerViewModel
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string Document { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(120)]
    public string Email { get; set; } = string.Empty;

    [Required, Phone, StringLength(30)]
    public string Phone { get; set; } = string.Empty;

    [StringLength(180)]
    public string Address { get; set; } = string.Empty;

    [Required]
    public string AgeText { get; set; } = string.Empty;
}
