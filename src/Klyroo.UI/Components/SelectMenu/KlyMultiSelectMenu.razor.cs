namespace Klyroo.UI;

/// <summary>
/// A searchable multi-select dropdown whose value is a list (<c>IReadOnlyList&lt;TValue&gt;</c>): filtering and keyboard navigation run in the browser
/// (or against a remote <see cref="KlyOptionsProvider{TValue}"/>), and each selected value posts under <c>Name</c>.
/// For picking a single value with search, use <see cref="KlySelectMenu{TValue}"/>.
/// </summary>
public partial class KlyMultiSelectMenu<TValue>;
