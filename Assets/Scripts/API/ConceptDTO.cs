public class ConceptDTO : BaseDTO
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Level { get; set; }
    public int Experiance { get; set; }
    public int Rank { get; set; }
    public RarityType Rarity { get; set; }
}