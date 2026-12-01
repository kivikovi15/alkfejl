var app = new TodoApp(new TodoRepository("todos.txt"));
app.Run();

// ---- Model ----
public class TodoItem
{
    public string Title { get; set; }
    public bool Done { get; set; }

    public TodoItem(string title, bool done = false)
    {
        Title = title;
        Done = done;
    }
}

// ---- Persistence ----
public class TodoRepository
{
    private readonly string _filePath;

    public TodoRepository(string filePath)
    {
        _filePath = filePath;
    }

    public List<TodoItem> Load()
    {
        if (!File.Exists(_filePath))
            return new List<TodoItem>();

        string[] lines = File.ReadAllLines(_filePath);
        var todos = new List<TodoItem>();

        foreach (string line in lines)
        {
            string[] parts = line.Split('|', 2);

            if (parts.Length == 2
                && bool.TryParse(parts[0], out bool done))
            {
                todos.Add(new TodoItem(parts[1], done));
            }
        }

        return todos;
    }

    public void Save(List<TodoItem> todos)
    {
        var lines = new List<string>();

        foreach (TodoItem todo in todos)
        {
            lines.Add($"{todo.Done}|{todo.Title}");
        }

        File.WriteAllLines(_filePath, lines);
    }
}

// ---- Application logic and user interface ----
public class TodoApp
{
    private readonly TodoRepository _repository;
    private readonly List<TodoItem> _todos;

    public TodoApp(TodoRepository repository)
    {
        _repository = repository;
        _todos = _repository.Load();
    }

    public void Run()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n1) List  2) Add  3) Complete  4) Delete 5) Quit");
            Console.Write("Choose: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1":
                    ShowList();
                    break;

                case "2":
                    AddTask();
                    break;

                case "3":
                    ChangeStatus(done: true);
                    break;

                case "4":
                    DeleteTask();
                    break;

                case "5":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }

        _repository.Save(_todos);
        Console.WriteLine("Goodbye! Your tasks were saved.");
    }

    private void ShowList()
    {
        if (_todos.Count == 0)
        {
            Console.WriteLine("No tasks yet.");
            return;
        }

        for (int i = 0; i < _todos.Count; i++)
        {
            string mark = _todos[i].Done ? "x" : " ";
            Console.WriteLine($"{i + 1}. [{mark}] {_todos[i].Title}");
        }
    }

    private void AddTask()
    {
        Console.Write("Task title: ");
        string? title = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(title))
        {
            Console.WriteLine("Title cannot be empty.");
            return;
        }

        _todos.Add(new TodoItem(title.Trim()));
        Console.WriteLine("Task added.");
    }

    private void ChangeStatus(bool done)
    {
        int? index = ReadIndex();

        if (index is null)
            return;

        _todos[index.Value].Done = done;
        Console.WriteLine("Task updated.");
    }

    private void DeleteTask()
    {
        int? index = ReadIndex();

        if (index is null)
            return;

        _todos.RemoveAt(index.Value);
        Console.WriteLine("Task deleted.");
    }

    private int? ReadIndex()
    {
        ShowList();

        if (_todos.Count == 0)
            return null;

        Console.Write("Enter task number: ");

        if (int.TryParse(Console.ReadLine(), out int number)
            && number >= 1
            && number <= _todos.Count)
        {
            return number - 1;
        }

        Console.WriteLine("That isn't a valid task number.");
        return null;
    }
}