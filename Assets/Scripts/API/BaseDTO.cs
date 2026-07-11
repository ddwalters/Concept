public abstract class BaseDTO
{
    int Id { get; set;  }

    public bool ShouldSerializeId() => Id != 0;
}