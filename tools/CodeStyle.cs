#:package Microsoft.CodeAnalysis.CSharp@5.0.0
#:property PublishAot=false

using System.Diagnostics;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

/// <summary>
/// Comprueba las reglas complementarias que no cubre el formateador de .NET.
/// </summary>
internal static class CodeStyle
{
	/// <summary>
	/// Audita todos los archivos propios, incluidos los nuevos, sin modificarlos.
	/// </summary>
	private static int Main()
	{
		ProcessStartInfo startInfo = new("git", "ls-files -z --cached --others --exclude-standard")
		{
			RedirectStandardOutput = true
		};

		using Process process = Process.Start(startInfo)!;
		string output = process.StandardOutput.ReadToEnd();
		process.WaitForExit();

		if (process.ExitCode != 0)
		{
			return process.ExitCode;
		}

		int errors = 0;
		int files = 0;
		Dictionary<string, int> inventory = new();

		IEnumerable<string> paths = output.Split('\0', StringSplitOptions.RemoveEmptyEntries)
			.Distinct();

		foreach (string path in paths)
		{
			if (path.StartsWith(".opencode") || path.StartsWith("src/Mvc/wwwroot/lib/") ||
				!File.Exists(path) || Path.GetExtension(path) == ".ico")
			{
				continue;
			}

			string extension = Path.GetExtension(path);
			inventory[extension] = inventory.GetValueOrDefault(extension) + 1;
			files++;

			if (path == "package-lock.json")
			{
				continue;
			}

			string text = File.ReadAllText(path);

			if (extension is ".cs" or ".cshtml" or ".js" or ".mjs" or ".css" or
				".json" or ".csproj" or ".yml" or ".yaml")
			{
				string[] lines = text.Replace("\r\n", "\n").Split('\n');

				for (int index = 0; index < lines.Length; index++)
				{
					if (ExpandTabs(lines[index]).Length > 100)
					{
						Console.WriteLine($"{path}:{index + 1}: supera las 100 columnas");
						errors++;
					}
				}
			}

			if (extension == ".cs")
			{
				errors += CheckStatementSpacing(path, text);
			}
		}

		Console.WriteLine($"Archivos propios: {files}; incumplimientos: {errors}.");

		foreach (KeyValuePair<string, int> item in inventory.OrderBy(item => item.Key))
		{
			Console.WriteLine($"  {item.Key}: {item.Value}");
		}

		return errors == 0 ? 0 : 1;
	}

	/// <summary>
	/// Valida la separación de sentencias multilínea y estructuras de control mediante Roslyn.
	/// </summary>
	private static int CheckStatementSpacing(string path, string text)
	{
		SyntaxNode root = CSharpSyntaxTree.ParseText(text).GetRoot();
		int errors = 0;

		foreach (BlockSyntax block in root.DescendantNodes().OfType<BlockSyntax>())
		{
			for (int index = 1; index < block.Statements.Count; index++)
			{
				StatementSyntax previous = block.Statements[index - 1];
				StatementSyntax current = block.Statements[index];

				if (!NeedsSeparation(previous) && !NeedsSeparation(current))
				{
					continue;
				}

				string gap = text[previous.Span.End..current.SpanStart];

				if (string.IsNullOrWhiteSpace(gap) &&
					gap.Count(character => character == '\n') != 2)
				{
					int line = current.GetLocation().GetLineSpan().StartLinePosition.Line + 1;
					Console.WriteLine($"{path}:{line}: falta una línea vacía entre sentencias");
					errors++;
				}
			}
		}

		return errors;
	}

	/// <summary>
	/// Reconoce las sentencias multilínea y las estructuras de control.
	/// </summary>
	private static bool NeedsSeparation(StatementSyntax statement)
	{
		FileLinePositionSpan span = statement.GetLocation().GetLineSpan();

		return span.StartLinePosition.Line != span.EndLinePosition.Line ||
			statement is IfStatementSyntax or ForStatementSyntax or ForEachStatementSyntax or
			WhileStatementSyntax or DoStatementSyntax or SwitchStatementSyntax or
			TryStatementSyntax;
	}

	/// <summary>
	/// Mide columnas visuales con tabulaciones cada cuatro posiciones.
	/// </summary>
	private static string ExpandTabs(string text)
	{
		StringBuilder result = new();

		foreach (char character in text)
		{
			if (character == '\t')
			{
				result.Append(' ', 4 - result.Length % 4);
			}
			else
			{
				result.Append(character);
			}
		}

		return result.ToString();
	}
}
