using mongodb.test;

var mongo = new MongoService();

// CREATE
var newPerson = new Person { Name = "Daniel", Age = 30 };
await mongo.CreateAsync(newPerson);
Console.WriteLine("Pessoa criada!");

Console.ReadLine();

// READ
var all = await mongo.GetAllAsync();
Console.WriteLine("Todas as pessoas:");
all.ForEach(p => Console.WriteLine($"{p.Id} - {p.Name} ({p.Age})"));

Console.ReadLine();

// UPDATE
if (all.Count > 0)
{
    var first = all.First();
    first.Age = 35;
    await mongo.UpdateAsync(first.Id, first);
    Console.WriteLine($"Pessoa {first.Name} atualizada para idade {first.Age}");
}

Console.ReadLine();

// DELETE
if (all.Count > 0)
{
    var first = all.First();
    await mongo.DeleteAsync(first.Id);
    Console.WriteLine($"Pessoa {first.Name} deletada.");
}

Console.ReadLine();