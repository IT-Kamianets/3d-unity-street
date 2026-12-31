using UnityEngine;

namespace ITKamianets.Engine.Street
{
	/// <summary>What stands around the building in one part of the city, and the colour of its light.</summary>
	public sealed class PlaceView : MonoBehaviour
	{
		/// <summary>The id of the location in the game.</summary>
		public string LocationId;
		public Color Tint = Color.white;
	}
}
