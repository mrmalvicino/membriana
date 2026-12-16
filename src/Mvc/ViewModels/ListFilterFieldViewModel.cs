namespace Mvc.ViewModels;

/// <summary>
/// Configura un criterio aplicado a los atributos normalizados de las filas de un listado.
/// </summary>
public class ListFilterFieldViewModel(
	string key,
	string label,
	string type = "search",
	string comparison = "contains")
{
	public string Key { get; } = key;
	public string Label { get; } = label;
	public string Type { get; } = type;
	public string Comparison { get; } = comparison;

	/// <summary>
	/// Opciones de selección; si están vacías, se obtienen de los registros renderizados.
	/// </summary>
	public IReadOnlyDictionary<string, string> Options
	{
		get; init;
	} =
		new Dictionary<string, string>();
}
