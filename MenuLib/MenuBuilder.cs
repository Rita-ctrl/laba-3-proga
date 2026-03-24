using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace MenuLib;

public sealed class MenuBuilder
{
    private readonly IReadOnlyList<MenuNode> _nodes;

    public MenuBuilder(string menuFilePath = "menu.txt")
    {
        _nodes = ParseMenuFile(menuFilePath);
    }

    public void Build(
        MenuStrip menuStrip,
        IReadOnlyDictionary<string, int>? statusByItemName,
        Action<string, string>? onMenuItemClick)
    {
        if (menuStrip is null)
        {
            throw new ArgumentNullException(nameof(menuStrip));
        }

        menuStrip.Items.Clear();
        var stack = new Stack<ToolStripMenuItem>();

        foreach (var node in _nodes)
        {
            while (stack.Count > node.Level)
            {
                stack.Pop();
            }

            var status = ResolveStatus(node.Title, statusByItemName);
            if (status == 2)
            {
                continue;
            }

            var item = new ToolStripMenuItem(node.Title)
            {
                Enabled = status == 0
            };

            if (!string.IsNullOrWhiteSpace(node.HandlerName))
            {
                item.Click += (_, _) => onMenuItemClick?.Invoke(node.Title, node.HandlerName);
            }

            if (node.Level == 0 || stack.Count == 0)
            {
                menuStrip.Items.Add(item);
            }
            else
            {
                stack.Peek().DropDownItems.Add(item);
            }

            stack.Push(item);
        }
    }

    private static int ResolveStatus(string title, IReadOnlyDictionary<string, int>? statusByItemName)
    {
        if (statusByItemName is null)
        {
            return 0;
        }

        return statusByItemName.TryGetValue(title, out var status) ? status : 0;
    }

    private static IReadOnlyList<MenuNode> ParseMenuFile(string menuFilePath)
    {
        if (!File.Exists(menuFilePath))
        {
            throw new FileNotFoundException("Menu file was not found.", menuFilePath);
        }

        var result = new List<MenuNode>();
        var lines = File.ReadAllLines(menuFilePath);

        foreach (var raw in lines)
        {
            var line = raw.Trim();
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith("//", StringComparison.Ordinal))
            {
                continue;
            }

            result.Add(ParseLine(line));
        }

        return result;
    }

    private static MenuNode ParseLine(string line)
    {
        var quoted = Regex.Match(
            line,
            @"^(?<level>\d+)\s+""(?<title>[^""]+)""(?:\s+(?<third>\S+))?(?:\s+(?<fourth>\S+))?$");

        if (quoted.Success)
        {
            var level = int.Parse(quoted.Groups["level"].Value, CultureInfo.InvariantCulture);
            var title = quoted.Groups["title"].Value;
            var third = quoted.Groups["third"].Value;
            var fourth = quoted.Groups["fourth"].Value;
            var handler = NormalizeHandler(third, fourth);
            return new MenuNode(level, title, handler);
        }

        var tokens = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (tokens.Length < 2)
        {
            throw new FormatException($"Invalid menu line: '{line}'");
        }

        var itemLevel = int.Parse(tokens[0], CultureInfo.InvariantCulture);
        var itemTitle = tokens[1];

        string? itemHandler = null;
        if (tokens.Length == 3)
        {
            itemHandler = NormalizeHandler(tokens[2], null);
        }
        else if (tokens.Length >= 4)
        {
            itemHandler = NormalizeHandler(tokens[2], tokens[3]);
        }

        return new MenuNode(itemLevel, itemTitle, itemHandler);
    }

    private static string? NormalizeHandler(string? thirdToken, string? fourthToken)
    {
        if (!string.IsNullOrWhiteSpace(fourthToken))
        {
            return fourthToken == "0" ? null : fourthToken;
        }

        if (string.IsNullOrWhiteSpace(thirdToken))
        {
            return null;
        }

        return thirdToken == "0" ? null : thirdToken;
    }

    private sealed record MenuNode(int Level, string Title, string? HandlerName);
}
