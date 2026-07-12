public abstract class BaseDTO
{
    public int Id { get; set; }

    public bool ShouldSerializeId() => Id != 0;
}