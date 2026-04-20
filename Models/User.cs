using System.ComponentModel.DataAnnotations;
public class User
{
    public int Id { get; set; }

    [Required]
    [StringLength(10)]
    [RegularExpression(@"^[0-9]+$", ErrorMessage = "Chỉ số")]
    public string Username { get; set; }

    [Required]
    [StringLength(20)]
    [RegularExpression(@"^[a-zA-Z]+$", ErrorMessage = "Chỉ chữ")]
    public string Password { get; set; }
}

