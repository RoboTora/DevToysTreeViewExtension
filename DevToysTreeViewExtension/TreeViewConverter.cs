using System.Text;

namespace DevToysTreeViewExtension;

internal static class TreeViewConverter
{
    private sealed class Node
    {
        public string Label { get; set; } = "";
        public List<Node> Children { get; } = new();
    }

    public static string Convert(string? input, bool appendSlashForFolders = true)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return string.Empty;
        }

        List<Node> roots = Parse(input);
        var sb = new StringBuilder();
        foreach (Node root in roots)
        {
            string suffix = appendSlashForFolders && root.Children.Count > 0 ? "/" : "";
            sb.Append(root.Label).Append(suffix).Append('\n');
            RenderChildren(root.Children, indent: "", sb, appendSlashForFolders);
        }
        return sb.ToString().TrimEnd('\r', '\n');
    }

    private static List<Node> Parse(string input)
    {
        var roots = new List<Node>();
        var stack = new Stack<(int depth, Node node)>();

        string[] lines = input.Replace("\r\n", "\n").Split('\n');
        foreach (string rawLine in lines)
        {
            if (string.IsNullOrWhiteSpace(rawLine))
            {
                continue;
            }

            int depth = CountLeadingWhitespace(rawLine);
            string label = StripBullet(rawLine.Substring(depth));

            if (label.Length == 0)
            {
                continue;
            }

            var node = new Node { Label = label };

            while (stack.Count > 0 && stack.Peek().depth >= depth)
            {
                stack.Pop();
            }

            if (stack.Count == 0)
            {
                roots.Add(node);
            }
            else
            {
                stack.Peek().node.Children.Add(node);
            }

            stack.Push((depth, node));
        }

        return roots;
    }

    private static int CountLeadingWhitespace(string line)
    {
        int i = 0;
        while (i < line.Length && (line[i] == ' ' || line[i] == '\t'))
        {
            i++;
        }
        return i;
    }

    private static string StripBullet(string text)
    {
        if (text.Length >= 2 && (text[0] == '-' || text[0] == '*' || text[0] == '+' || text[0] == '•')
            && (text[1] == ' ' || text[1] == '\t'))
        {
            return text.Substring(2).TrimStart(' ', '\t');
        }
        return text;
    }

    private static void RenderChildren(List<Node> nodes, string indent, StringBuilder sb, bool appendSlashForFolders)
    {
        for (int i = 0; i < nodes.Count; i++)
        {
            Node node = nodes[i];
            bool isLast = i == nodes.Count - 1;
            string connector = isLast ? "└── " : "├── ";
            bool hasChildren = node.Children.Count > 0;
            string suffix = appendSlashForFolders && hasChildren ? "/" : "";

            sb.Append(indent).Append(connector).Append(node.Label).Append(suffix).Append('\n');

            string childIndent = indent + (isLast ? "    " : "│   ");
            RenderChildren(node.Children, childIndent, sb, appendSlashForFolders);
        }
    }
}
