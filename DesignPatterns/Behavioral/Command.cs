namespace DesignPatterns.Behavioral;

/// <summary>
/// COMMAND PATTERN
/// Encapsulates a request as an object, allowing undo/redo, queuing, and logging.
/// Use case: text editor undo/redo, transaction scripts, UI button actions, job queues.
/// </summary>

// Command interface
public interface ICommand
{
    void Execute();
    void Undo();
    string Description { get; }
}

// Receiver — the object that actually does the work
public class TextEditor
{
    private readonly System.Text.StringBuilder _buffer = new();

    public void Insert(string text, int position)
    {
        _buffer.Insert(position, text);
    }

    public void Delete(int position, int length)
    {
        if (position < _buffer.Length)
            _buffer.Remove(position, Math.Min(length, _buffer.Length - position));
    }

    public string GetText() => _buffer.ToString();
}

// Concrete commands
public class InsertTextCommand : ICommand
{
    private readonly TextEditor _editor;
    private readonly string _text;
    private readonly int _position;

    public InsertTextCommand(TextEditor editor, string text, int position)
    {
        _editor = editor; _text = text; _position = position;
    }

    public string Description => $"Insert \"{_text}\" at {_position}";
    public void Execute() => _editor.Insert(_text, _position);
    public void Undo()    => _editor.Delete(_position, _text.Length);
}

public class DeleteTextCommand : ICommand
{
    private readonly TextEditor _editor;
    private readonly int _position;
    private readonly int _length;
    private string _deletedText = "";

    public DeleteTextCommand(TextEditor editor, int position, int length)
    {
        _editor = editor; _position = position; _length = length;
    }

    public string Description => $"Delete {_length} chars at {_position}";

    public void Execute()
    {
        _deletedText = _editor.GetText().Substring(
            _position, Math.Min(_length, _editor.GetText().Length - _position));
        _editor.Delete(_position, _length);
    }

    public void Undo() => _editor.Insert(_deletedText, _position);
}

// Invoker — manages command history
public class CommandHistory
{
    private readonly Stack<ICommand> _history = new();
    private readonly Stack<ICommand> _redoStack = new();

    public void Execute(ICommand command)
    {
        command.Execute();
        _history.Push(command);
        _redoStack.Clear(); // new action clears redo history
        Console.WriteLine($"  [CMD] Execute: {command.Description}");
    }

    public void Undo()
    {
        if (!_history.TryPop(out var cmd)) { Console.WriteLine("  [CMD] Nothing to undo"); return; }
        cmd.Undo();
        _redoStack.Push(cmd);
        Console.WriteLine($"  [CMD] Undo: {cmd.Description}");
    }

    public void Redo()
    {
        if (!_redoStack.TryPop(out var cmd)) { Console.WriteLine("  [CMD] Nothing to redo"); return; }
        cmd.Execute();
        _history.Push(cmd);
        Console.WriteLine($"  [CMD] Redo: {cmd.Description}");
    }
}

public static class CommandDemo
{
    public static void Run()
    {
        Console.WriteLine("\n=== COMMAND PATTERN ===");
        Console.WriteLine("Goal: Encapsulate actions as objects to support undo/redo.\n");

        var editor  = new TextEditor();
        var history = new CommandHistory();

        history.Execute(new InsertTextCommand(editor, "Hello", 0));
        Console.WriteLine($"  Buffer: \"{editor.GetText()}\"");

        history.Execute(new InsertTextCommand(editor, " World", 5));
        Console.WriteLine($"  Buffer: \"{editor.GetText()}\"");

        history.Execute(new DeleteTextCommand(editor, 5, 6));
        Console.WriteLine($"  Buffer: \"{editor.GetText()}\"");

        history.Undo();
        Console.WriteLine($"  Buffer: \"{editor.GetText()}\"");

        history.Undo();
        Console.WriteLine($"  Buffer: \"{editor.GetText()}\"");

        history.Redo();
        Console.WriteLine($"  Buffer: \"{editor.GetText()}\"");
    }
}
