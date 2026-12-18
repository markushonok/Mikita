using System.Threading.Tasks;

namespace Mikita.Loading;

/// <summary>
/// Controls the useful lifetime of an arbitrary resource.
/// </summary>
/// <remarks>
/// The resource and its application-specific capabilities remain hidden
/// behind this lifecycle pair. A load may keep alive anything from one node
/// or connection to the whole game. The interface fixes only these two
/// operations; their meaning is defined by the composition. A repeated
/// <see cref="Request"/> or <see cref="Release"/> may count, be ignored, or
/// fail, and calls may overlap. Unlike <see cref="Mikita.Steps.IStep"/>, no
/// strict alternation of the pair is implied, so read the concrete
/// composition before relying on a behavior.
/// </remarks>
public interface ILoad
	{
		/// <summary>
		/// Brings the resource into its useful living state.
		/// </summary>
		Task Request();

		/// <summary>
		/// Ends the resource's lifetime.
		/// </summary>
		Task Release();
	}
