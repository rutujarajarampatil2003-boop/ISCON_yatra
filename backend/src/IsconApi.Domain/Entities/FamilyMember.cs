namespace IsconApi.Domain.Entities;

public class FamilyMember
{
    public int Id { get; set; }
    public string YatriId { get; set; } = null!;
    public string Name { get; set; } = null!;
    public int Age { get; set; }
    public string Gender { get; set; } = null!; // Male, Female, Other
    public string Relationship { get; set; } = null!;
    public decimal? AmountPaid { get; set; } = 0;

    // Navigation property
    public Yatri Yatri { get; set; } = null!;
}
