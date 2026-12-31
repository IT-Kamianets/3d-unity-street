using UnityEngine;

namespace ITKamianets.Engine.Street
{
	public enum FloorKind { Concrete, Planks, Tiles, Terrazzo }

	/// <summary>The colours of plants, ground and sky.</summary>
	public static class StreetColours
	{
		public static readonly Color Leaf = Hex(0x4E8B57);
		public static readonly Color LeafDark = Hex(0x35683F);
		public static readonly Color Pavement = Hex(0xCBBFAE);
		public static readonly Color Grass = Hex(0x86A65C);
		public static readonly Color GrassDark = Hex(0x5B7F3C);
		public static readonly Color GrassDry = Hex(0xC2B678);
		public static readonly Color Road = Hex(0x5C6068);
		/// <summary>Lines on the road, and the light that walls throw back.</summary>
		public static readonly Color Warm = Hex(0xF1E2C8);
		public static readonly Color Dark = Hex(0x2B2A2E);
		public static readonly Color Stone = Hex(0x6E675C);

		public static readonly Color MorningSky = Hex(0xCFE3E6);
		public static readonly Color EveningSky = Hex(0xE9B98F);
		public static readonly Color NightSky = Hex(0x26324A);
		public static readonly Color Sun = Hex(0xFFEBCB);
		public static readonly Color LowSun = Hex(0xFFB877);
		public static readonly Color Moon = Hex(0x8FA6D6);
		public static readonly Color ShadeDay = Hex(0x9FB4C2);
		public static readonly Color ShadeNight = Hex(0x3A4766);
		public static readonly Color Bounce = Hex(0x8A715A);

		static Color Hex(int rgb) => new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f);
	}
}
