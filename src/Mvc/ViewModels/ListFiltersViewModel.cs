namespace Mvc.ViewModels;

/// <summary>
/// Vincula los controles de filtrado con una tabla de la vista.
/// </summary>
public class ListFiltersViewModel
{
	public string TableId { get; init; } = "filtered-list";
	public IReadOnlyList<ListFilterFieldViewModel> Fields { get; init; } = [];
}
