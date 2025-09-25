namespace mongodb.test;

public class Person
{
    public string Id { get; set; } = null!;  // Mongo usa _id
    public string Name { get; set; } = null!;
    public int Age { get; set; }
}
