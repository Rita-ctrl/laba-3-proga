namespace AuthLib;

public sealed class UserAuth
{
    private readonly Dictionary<string, UserDefinition> _users;

    public UserAuth(string usersFilePath = "USERS.txt")
    {
        _users = ParseUsers(usersFilePath);
    }

    public bool TryAuthorize(string userName, string password, out AuthorizedUser? authorizedUser)
    {
        authorizedUser = null;

        if (!_users.TryGetValue(userName, out var user))
        {
            return false;
        }

        if (!string.Equals(user.Password, password, StringComparison.Ordinal))
        {
            return false;
        }

        authorizedUser = new AuthorizedUser(userName, user.StatusByItem);
        return true;
    }

    private static Dictionary<string, UserDefinition> ParseUsers(string usersFilePath)
    {
        if (!File.Exists(usersFilePath))
        {
            throw new FileNotFoundException("Users file was not found.", usersFilePath);
        }

        var users = new Dictionary<string, UserDefinition>(StringComparer.OrdinalIgnoreCase);
        UserDefinition? current = null;

        foreach (var raw in File.ReadAllLines(usersFilePath))
        {
            var line = raw.Trim();
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith("//", StringComparison.Ordinal))
            {
                continue;
            }

            if (line.StartsWith('#'))
            {
                var creds = line[1..].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (creds.Length < 2)
                {
                    throw new FormatException($"Invalid user header line: '{line}'");
                }

                current = new UserDefinition(
                    creds[0],
                    creds[1],
                    new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase));

                users[current.UserName] = current;
                continue;
            }

            if (current is null)
            {
                throw new FormatException("User item status defined before a #user header.");
            }

            var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2 || !int.TryParse(parts[^1], out var status))
            {
                throw new FormatException($"Invalid status line: '{line}'");
            }

            var itemName = string.Join(' ', parts[..^1]);
            current.StatusByItem[itemName] = status;
        }

        return users;
    }

    private sealed class UserDefinition
    {
        public UserDefinition(string userName, string password, Dictionary<string, int> statusByItem)
        {
            UserName = userName;
            Password = password;
            StatusByItem = statusByItem;
        }

        public string UserName { get; }
        public string Password { get; }
        public Dictionary<string, int> StatusByItem { get; }
    }
}

public sealed class AuthorizedUser
{
    public AuthorizedUser(string userName, IReadOnlyDictionary<string, int> statusByItem)
    {
        UserName = userName;
        StatusByItem = statusByItem;
    }

    public string UserName { get; }
    public IReadOnlyDictionary<string, int> StatusByItem { get; }
}
