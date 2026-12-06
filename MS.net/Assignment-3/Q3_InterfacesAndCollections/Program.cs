namespace Q3_InterfacesAndCollections;

public interface IEntity
{
    int Id { get; }
}

public interface IDisplayable
{
    void Display();
}

public interface IRepository<T> where T : IEntity
{
    void Add(T item);
    T? GetById(int id);
    bool Remove(int id);
    IReadOnlyCollection<T> GetAll();
}

public class Student : IEntity, IDisplayable
{
    public int Id { get; }
    public string Name { get; set; }
    public string Course { get; set; }

    public Student(int id, string name, string course)
    {
        Id = id;
        Name = name;
        Course = course;
    }

    public void Display()
    {
        Console.WriteLine($"[Student #{Id}] {Name} - Course: {Course}");
    }
}

public class InMemoryRepository<T> : IRepository<T> where T : IEntity
{
    private readonly Dictionary<int, T> _storage = new();

    public void Add(T item) => _storage[item.Id] = item;

    public T? GetById(int id) => _storage.TryGetValue(id, out T? item) ? item : default;

    public bool Remove(int id) => _storage.Remove(id);

    public IReadOnlyCollection<T> GetAll() => _storage.Values.ToList().AsReadOnly();
}

class Program
{
    static void Main(string[] args)
    {
        IRepository<Student> studentRepo = new InMemoryRepository<Student>();
        studentRepo.Add(new Student(101, "Aarav", "PG-DAC"));
        studentRepo.Add(new Student(102, "Diya", "PG-DBDA"));
        studentRepo.Add(new Student(103, "Rohan", "PG-DAC"));

        // Store IDisplayables in a List<IDisplayable>
        List<IDisplayable> displayList = new(studentRepo.GetAll());

        Console.WriteLine("=== All Students (via IRepository & List<IDisplayable>) ===");
        foreach (IDisplayable item in displayList)
        {
            item.Display();
        }

        // Lookup by ID
        Console.WriteLine("\n=== Lookup Student #102 ===");
        studentRepo.GetById(102)?.Display();

        // Remove and show remaining
        studentRepo.Remove(101);
        Console.WriteLine($"\nAfter removing #101, remaining count: {studentRepo.GetAll().Count}");
    }
}
