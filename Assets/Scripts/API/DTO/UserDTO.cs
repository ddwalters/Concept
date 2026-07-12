using System;

public class UserDTO : BaseDTO
{
    public string GoogleId { get; set; }
    public string Email { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public string DisplayName { get; set; }
    public int Level { get; set; }
    public int Experiance { get; set; }
    public int Gold { get; set; }
    public int Shards { get; set; }
}