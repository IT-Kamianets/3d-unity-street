using System.Collections.Generic;
using ITKamianets.Engine.Graybox.EditorTools;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace ITKamianets.Engine.Street.EditorTools
{
	/// <summary>
	/// Builds what stands around a building: road, lawns, grass, houses, weather and light. The building stands in the middle with
	/// its front against the z axis; the fields say how much place it takes.
	/// </summary>
	public sealed class StreetBuilder
	{
		public const float LawnHeight = -0.03f;
		public const float RoadHeight = -0.15f;
		public const float NearKerb = -8.4f;
		public const float FarKerb = -17.45f;
		/// <summary>From here on each side the houses of the street stand on our side of the road too.</summary>
		public float FirstNeighbour = 21f;
		/// <summary>The road ends at a house: behind it there is only haze.</summary>
		const float StreetEnd = 62f;
		const float GroundEnd = 90f;
		const float Square = 2f;
		const int Kinds = 3;

		/// <summary>From here to the side the ground beside the building is lawn; the pavement stays in front and around the walls.</summary>
		public float LawnFrom = 8.4f;
		public float LawnFront = -4.2f;
		public float PavementBack = 5.1f;
		/// <summary>Snow begins here to the side, close to the walls.</summary>
		public float SnowFrom = 7.4f;
		/// <summary>Half of the width and the depth where no rain falls.</summary>
		public Vector2 DryHalf = new Vector2(7.6f, 5.6f);
		/// <summary>Blades grow so far to the side and to the back.</summary>
		public Vector2 GrassTo = new Vector2(21f, 13f);
		/// <summary>No blades grow here in the place with the id <see cref="BareIn"/>, for example under a playground.</summary>
		public Rect Bare;
		public string BareIn;
		/// <summary>The id of every square of grass, so a game can take some away later.</summary>
		public string GrassId = "nature/grass";
		/// <summary>Trees close to the building: x, z, model, size.</summary>
		public (float X, float Z, string Id, float Size)[] Trees = new (float, float, string, float)[0];
		/// <summary>Lamps on the near side of the road.</summary>
		public float[] Lamps = { -9.3f, 9.3f };

		public Transform Street(Transform world)
		{
			var street = ShapeKit.Group(world, "Street", default, 0f, "environment/street");
			ShapeKit.Soft(street, "Grass", new Vector3(0f, -0.36f, 4f), new Vector3(60f, 0.4f, 40f), StreetColours.Grass, 0.02f);
			ShapeKit.Soft(street, "Pavement", new Vector3(0f, -0.2f, (LawnFront - 8.3f) * 0.5f), new Vector3(60f, 0.36f, LawnFront + 8.3f), StreetColours.Pavement, 0.03f);
			ShapeKit.Soft(street, "PavementHouse", new Vector3(0f, -0.2f, (LawnFront + PavementBack) * 0.5f), new Vector3(LawnFrom * 2f, 0.36f, PavementBack - LawnFront), StreetColours.Pavement, 0.03f);
			BuildLawns(street);
			Kerb(street, 0f, 60f, NearKerb);
			ShapeKit.Soft(street, "Road", new Vector3(0f, -0.3f, -13f), new Vector3(60f, 0.3f, 9f), StreetColours.Road, 0.02f);
			for (var x = -28; x <= 28; x += 4) ShapeKit.Soft(street, "Line", new Vector3(x, -0.145f, -13f), new Vector3(1.8f, 0.02f, 0.16f), StreetColours.Warm, 0.005f);
			foreach (var (x, z, id, size) in Trees) Tree(street, new Vector3(x, 0f, z), id, size);
			foreach (var x in Lamps) StreetLamp(street, new Vector3(x, 0f, -8f));
			return street;
		}

		void BuildLawns(Transform street)
		{
			var lawn = ShapeKit.Lawn();
			void Bed(string name, float left, float right, float front, float back)
			{
				var bed = ShapeKit.Soft(street, name, new Vector3((left + right) * 0.5f, LawnHeight - 0.1f, (front + back) * 0.5f), new Vector3(right - left, 0.2f, back - front), StreetColours.Grass, 0.02f);
				bed.GetComponent<Renderer>().sharedMaterial = lawn;
			}
			Bed("LawnBack", -30f, 30f, PavementBack, 24f);
			Bed("LawnLeft", -30f, -LawnFrom, LawnFront, PavementBack);
			Bed("LawnRight", LawnFrom, 30f, LawnFront, PavementBack);
		}

		/// <summary>Blades on all lawns, and tufts between them.</summary>
		public void Grass(Transform world, PlaceView[] places)
		{
			var random = new System.Random(11);
			var everywhere = ShapeKit.Group(world, "Grass");
			var tufts = ShapeKit.Group(world, "Tufts");
			var ownBlades = new List<Transform>();
			var ownTufts = new List<Transform>();
			foreach (var place in places)
			{
				if (place.LocationId == BareIn) continue;
				ownBlades.Add(ShapeKit.Group(place.transform, "Grass"));
				ownTufts.Add(ShapeKit.Group(place.transform, "Tufts"));
			}

			foreach (var at in Squares())
			{
				var taken = Bare.Overlaps(new Rect(at.x - Square * 0.5f, at.y - Square * 0.5f, Square, Square));
				int kind = random.Next(Kinds), turn = random.Next(4);
				foreach (var parent in taken ? ownBlades : new List<Transform> { everywhere })
					Blades(parent, "Blades", ShapeKit.GrassSquare(kind, Square), new Vector3(at.x, LawnHeight, at.y), turn * 90f);
				if (random.NextDouble() > 0.55) continue;
				var spot = new Vector3(at.x + (float)random.NextDouble() * 1.4f - 0.7f, LawnHeight, at.y + (float)random.NextDouble() * 1.4f - 0.7f);
				var yaw = (float)random.NextDouble() * 360f;
				foreach (var parent in taken ? ownTufts : new List<Transform> { tufts })
					Blades(parent, "Tuft", ShapeKit.GrassTuft(kind), spot, yaw);
			}
		}

		IEnumerable<Vector2> Squares()
		{
			for (var z = LawnFront + Square * 0.5f; z < GrassTo.y; z += Square)
			{
				for (var x = LawnFrom + Square * 0.5f; x < GrassTo.x; x += Square)
				{
					yield return new Vector2(-x, z);
					yield return new Vector2(x, z);
				}
				// Behind the house.
				if (z - Square * 0.5f < PavementBack) continue;
				var many = Mathf.RoundToInt(LawnFrom * 2f / 2.1f);
				for (var i = 0; i < many; i++) yield return new Vector2((i - (many - 1) * 0.5f) * LawnFrom * 2f / many, z);
			}
		}

		void Blades(Transform parent, string name, Mesh mesh, Vector3 position, float yaw)
		{
			var blades = ShapeKit.Group(parent, name, position, yaw, GrassId).gameObject;
			blades.AddComponent<MeshFilter>().sharedMesh = mesh;
			var look = blades.AddComponent<MeshRenderer>();
			look.sharedMaterial = ShapeKit.GrassBlades();
			look.shadowCastingMode = ShadowCastingMode.Off;
			blades.isStatic = true;
		}

		/// <summary>
		/// What somebody sees who looks out of the door: the other side of the road, the neighbours of the house, and a street
		/// that goes on in both directions until a house closes it. Shown only in first person, together with <see cref="Haze"/>.
		/// </summary>
		public GameObject[] Across(IReadOnlyDictionary<string, (string[] Houses, float Gap)> rows, PlaceView[] places, Transform snow, Camera lens)
		{
			var all = new List<GameObject> { BuildHaze(lens) };
			Transform Begin(Transform parent)
			{
				var side = ShapeKit.Group(parent, "Across", default, 0f, "environment/across");
				all.Add(side.gameObject);
				return side;
			}
			const float wing = GroundEnd - 30f, middle = 30f + wing / 2f;
			var lawn = ShapeKit.Lawn();
			void Ground(Transform parent, string name, Material material, float left, float right, float front, float back, float top) =>
				ShapeKit.Soft(parent, name, new Vector3((left + right) / 2f, top - 0.1f, (front + back) / 2f), new Vector3(right - left, 0.2f, back - front), Color.white, 0.02f).GetComponent<Renderer>().sharedMaterial = material;

			var street = Begin(places[0].transform.parent);
			ShapeKit.Soft(street, "FarPavement", new Vector3(0f, -0.2f, -19.2f), new Vector3(GroundEnd * 2f, 0.36f, 3.6f), StreetColours.Pavement, 0.03f);
			Ground(street, "FarGrass", lawn, -GroundEnd, GroundEnd, -GroundEnd, -20.9f, -0.06f);
			Ground(street, "BackGrass", lawn, -GroundEnd, GroundEnd, 24f, GroundEnd, LawnHeight);
			Kerb(street, 0f, GroundEnd * 2f, FarKerb);
			foreach (var way in new[] { -1f, 1f })
			{
				ShapeKit.Soft(street, "FarRoad", new Vector3(way * middle, -0.3f, -13f), new Vector3(wing, 0.3f, 9f), StreetColours.Road, 0.02f);
				ShapeKit.Soft(street, "NearPavement", new Vector3(way * middle, -0.2f, (LawnFront - 8.3f) / 2f), new Vector3(wing, 0.36f, LawnFront + 8.3f), StreetColours.Pavement, 0.03f);
				Ground(street, "NearGrass", lawn, way > 0f ? 30f : -GroundEnd, way > 0f ? GroundEnd : -30f, LawnFront, 24f, LawnHeight);
				Kerb(street, way * middle, wing, NearKerb);
				for (var x = 32f; x < StreetEnd - 3f; x += 4f) ShapeKit.Soft(street, "Line", new Vector3(way * x, -0.145f, -13f), new Vector3(1.8f, 0.02f, 0.16f), StreetColours.Warm, 0.005f);
				foreach (var x in new[] { 27f, 45f }) StreetLamp(street, new Vector3(way * x, 0f, -8f));
				foreach (var x in new[] { 9.3f, 27f, 45f }) StreetLamp(street, new Vector3(way * x, 0f, -18.4f));
				foreach (var x in new[] { 18.6f, 33f, 47f }) Tree(street, new Vector3(way * x, LawnHeight, -2.6f), x < 30f ? "chestnut" : "maple", 1.15f);
				foreach (var x in new[] { 31f, 40f, 50f }) Tree(street, new Vector3(way * x, -0.06f, -22.4f), x < 45f ? "maple" : "chestnut", 1.15f);
			}
			foreach (var x in new[] { -24f, -14.5f, 0.5f, 9f, 19f }) Tree(street, new Vector3(x, -0.06f, -22.4f), x < 0f ? "maple" : "chestnut", 1.1f);
			// Parked on both sides of the road.
			foreach (var (x, colours) in new[] { (-41f, "car"), (-27f, "car-amber"), (29f, "car-green"), (38f, "car-amber") }) Car(street, new Vector3(x, 0f, -9.9f), colours);
			foreach (var (x, colours) in new[] { (-34f, "car-green"), (-19f, "car"), (16f, "car-amber"), (33f, "car") }) Car(street, new Vector3(x, 0f, -16.1f), colours);

			foreach (var place in places)
			{
				var (houses, gap) = rows[place.LocationId];
				var side = Begin(place.transform);
				// Opposite, and a second row that closes the gaps of the first one.
				Houses(side, houses, gap, -StreetEnd, StreetEnd, -26f, 180f);
				Houses(side, houses, gap, -StreetEnd - 5f, StreetEnd, -42f, 180f);
				// Behind the houses that are seen from above too.
				Houses(side, houses, gap, -StreetEnd, StreetEnd, 32f, 0f);
				foreach (var way in new[] { -1f, 1f })
				{
					Houses(side, houses, gap, way > 0f ? FirstNeighbour : -StreetEnd, way > 0f ? StreetEnd : -FirstNeighbour, -0.4f, 0f);
					// Across the road, so it does not run into nothing.
					var end = ShapeKit.Group(side, "StreetEnd", new Vector3(way * StreetEnd, 0f, -13f), way * 90f);
					Houses(end, houses, gap, -24f, 24f, 0f, 0f);
				}
			}

			// The same snow as in front of the house. It lies there only while the cover of the weather does.
			var cover = Begin(snow);
			var thin = ShapeKit.SnowyLawn();
			var white = ShapeKit.Paint(Color.white);
			Ground(cover, "FarPavement", white, -GroundEnd, GroundEnd, -20.9f, -17.6f, 0f);
			Ground(cover, "FarGrass", thin, -GroundEnd, GroundEnd, -GroundEnd, -20.9f, -0.02f);
			Ground(cover, "BackGrass", thin, -GroundEnd, GroundEnd, 24f, GroundEnd, 0.02f);
			foreach (var way in new[] { -1f, 1f })
			{
				float left = way > 0f ? 30f : -GroundEnd, right = way > 0f ? GroundEnd : -30f;
				Ground(cover, "NearPavement", white, left, right, -8.2f, LawnFront, 0.02f);
				Ground(cover, "NearGrass", thin, left, right, LawnFront, 24f, 0.02f);
			}
			foreach (var side in all) side.SetActive(false);
			return all.ToArray();
		}

		/// <summary>A row of houses from <paramref name="left"/> to <paramref name="right"/>, all with their front on one line.</summary>
		/// <param name="yaw">0 when they look against the z axis, 180 when they look along it.</param>
		public static void Houses(Transform parent, string[] ids, float gap, float left, float right, float front, float yaw)
		{
			var places = new List<(string Id, float X, float Depth, float Size)>();
			var x = left;
			for (var i = 0; ; i++)
			{
				var id = ids[i % ids.Length];
				var size = 1f + i % 3 * 0.05f;
				var room = StreetModels.SizeOf(id) * size;
				if (x + room.x > right) break;
				places.Add((id, x + room.x / 2f, room.z / 2f, size));
				x += room.x + gap;
			}
			// What is left over goes to both ends.
			var shift = (right - x + gap) / 2f;
			foreach (var (id, at, depth, size) in places)
				StreetModels.Place(ShapeKit.Group(parent, "Building", new Vector3(at + shift, 0f, front + (yaw == 0f ? depth : -depth)), yaw, "buildings/" + id), id, size: size);
		}

		public static void Building(Transform parent, string id, Vector3 position, float size) =>
			StreetModels.Place(ShapeKit.Group(parent, "Building", position, 0f, "buildings/" + id), id, size: size);

		public static void Car(Transform parent, Vector3 position, string colours)
		{
			var car = ShapeKit.Group(parent, "Car", position, 0f, "vehicles/car");
			// On the road, which is lower than the pavement, with the nose to the right.
			StreetModels.Place(car, "car", colours, yaw: -90f, smoothness: 0.5f).transform.localPosition = new Vector3(0f, RoadHeight, 0f);
		}

		public static void Kerb(Transform parent, float x, float length, float z) =>
			ShapeKit.Soft(parent, "Kerb", new Vector3(x, -0.2f, z), new Vector3(length, 0.38f, 0.24f), Color.Lerp(StreetColours.Pavement, StreetColours.Dark, 0.18f), 0.03f);

		public static void Tree(Transform parent, Vector3 position, string id, float size) =>
			StreetModels.Place(ShapeKit.Group(parent, "Tree", position, 0f, "nature/" + id), id, size: size, yaw: position.x * 40f, smoothness: 0.05f);

		public static void StreetLamp(Transform parent, Vector3 position)
		{
			var lamp = ShapeKit.Group(parent, "StreetLamp", position, 0f, "props/street-lamp");
			StreetModels.Place(lamp, "street-lamp", smoothness: 0.3f, light: 0.7f);
		}

		public static void Planter(Transform parent, Vector3 position, float length)
		{
			var planter = ShapeKit.Group(parent, "Planter", position, 0f, "props/planter");
			StreetModels.Place(planter, "planter", size: length / 2.6f);
			for (var i = 0; i < 4; i++)
				StreetModels.Place(planter, "bush", size: 0.72f, yaw: i * 100f, smoothness: 0.05f).transform.localPosition = new Vector3((i - 1.5f) * length * 0.235f, 0.45f, 0f);
		}

		public WeatherView Weather(Transform world)
		{
			var group = ShapeKit.Group(world, "Weather");
			var view = group.gameObject.AddComponent<WeatherView>();
			var random = new System.Random(5);
			Vector3 Place(int i)
			{
				while (true)
				{
					var place = new Vector3((float)random.NextDouble() * 32f - 16f, i * 0.31f % 9f, (float)random.NextDouble() * 24f - 13f);
					if (Mathf.Abs(place.x) > DryHalf.x || Mathf.Abs(place.z) > DryHalf.y) return place;
				}
			}
			var rain = new List<Transform>();
			var snow = new List<Transform>();
			for (var i = 0; i < 90; i++)
			{
				var drop = ShapeKit.Soft(group, "Drop", Place(i), new Vector3(0.03f, 0.55f, 0.03f), StreetColours.MorningSky, 0.01f, 0.5f);
				var flake = ShapeKit.Ball(group, "Flake", Place(i), Vector3.one * 0.11f, Color.white);
				foreach (var thing in new[] { drop, flake })
				{
					thing.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
					thing.SetActive(false);
				}
				rain.Add(drop.transform);
				snow.Add(flake.transform);
			}
			view.Rain = rain.ToArray();
			view.Snow = snow.ToArray();
			// Around the house, a little above the ground: white on the pavement, thin with grass in it on the lawns.
			var cover = ShapeKit.Group(group, "SnowCover");
			GameObject Lie(string name, float left, float right, float front, float back) =>
				ShapeKit.Soft(cover, name, new Vector3((left + right) * 0.5f, -0.08f, (front + back) * 0.5f), new Vector3(right - left, 0.2f, back - front), Color.white, 0.02f);
			var thin = ShapeKit.SnowyLawn();
			Lie("LawnBack", -30f, 30f, PavementBack, 24f).GetComponent<Renderer>().sharedMaterial = thin;
			Lie("LawnLeft", -30f, -LawnFrom, LawnFront, PavementBack).GetComponent<Renderer>().sharedMaterial = thin;
			Lie("LawnRight", LawnFrom, 30f, LawnFront, PavementBack).GetComponent<Renderer>().sharedMaterial = thin;
			Lie("PavementLeft", -30f, -SnowFrom, -8.2f, LawnFront);
			Lie("PavementRight", SnowFrom, 30f, -8.2f, LawnFront);
			Lie("WallLeft", -LawnFrom, -SnowFrom, LawnFront, PavementBack);
			Lie("WallRight", SnowFrom, LawnFrom, LawnFront, PavementBack);
			view.Cover = cover.gameObject;
			cover.gameObject.SetActive(false);
			return view;
		}

		// ---- Light ----

		public static Light Sun()
		{
			var sun = new GameObject("Sun").AddComponent<Light>();
			sun.type = LightType.Directional;
			sun.color = StreetColours.Sun;
			sun.intensity = 1.35f;
			sun.shadows = LightShadows.Soft;
			sun.shadowStrength = 0.72f;
			sun.transform.rotation = Quaternion.Euler(50f, -20f, 0f);
			RenderSettings.sun = sun;
			RenderSettings.skybox = null;
			RenderSettings.ambientMode = AmbientMode.Trilight;
			RenderSettings.ambientSkyColor = StreetColours.ShadeDay;
			RenderSettings.ambientEquatorColor = StreetColours.Warm;
			RenderSettings.ambientGroundColor = StreetColours.Bounce;
			RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom;
			RenderSettings.reflectionIntensity = 0f;
			// On in the saved scene, so that the build keeps the shaders. DayLight switches it off, Haze on again.
			RenderSettings.fog = true;
			RenderSettings.fogMode = FogMode.Linear;

			foreach (var guid in AssetDatabase.FindAssets("t:UniversalRenderPipelineAsset", new[] { "Assets/Settings" }))
			{
				var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(AssetDatabase.GUIDToAssetPath(guid));
				// The camera stands about 30 m away: the default distance would cut the shadows off.
				pipeline.shadowDistance = 60f;
				pipeline.shadowCascadeCount = 1;
				pipeline.supportsHDR = true;
				EditorUtility.SetDirty(pipeline);
			}
			return sun;
		}

		public static void Look(string name)
		{
			var path = ShapeKit.Folder + "/" + name + ".asset";
			AssetDatabase.DeleteAsset(path);
			var profile = ScriptableObject.CreateInstance<VolumeProfile>();
			AssetDatabase.CreateAsset(profile, path);
			Add<Tonemapping>(profile).mode.Override(TonemappingMode.Neutral);
			var bloom = Add<Bloom>(profile);
			bloom.intensity.Override(0.3f);
			bloom.threshold.Override(1.1f);
			Add<Vignette>(profile).intensity.Override(0.2f);
			var colours = Add<ColorAdjustments>(profile);
			colours.saturation.Override(10f);
			colours.contrast.Override(8f);
			colours.postExposure.Override(0.12f);
			EditorUtility.SetDirty(profile);

			var volume = new GameObject("Look").AddComponent<Volume>();
			volume.isGlobal = true;
			volume.sharedProfile = profile;
		}

		/// <summary>Far things get soft in first person, together with <see cref="Haze"/>.</summary>
		public static GameObject BuildHaze(Camera lens)
		{
			const string path = ShapeKit.Folder + "/FarBlur.asset";
			AssetDatabase.DeleteAsset(path);
			var profile = ScriptableObject.CreateInstance<VolumeProfile>();
			AssetDatabase.CreateAsset(profile, path);
			var depth = Add<DepthOfField>(profile);
			depth.mode.Override(DepthOfFieldMode.Gaussian);
			depth.gaussianStart.Override(26f);
			depth.gaussianEnd.Override(64f);
			depth.gaussianMaxRadius.Override(1.2f);
			depth.highQualitySampling.Override(true);
			EditorUtility.SetDirty(profile);

			var far = new GameObject("Haze");
			far.SetActive(false);
			var volume = far.AddComponent<Volume>();
			volume.isGlobal = true;
			volume.priority = 1f;
			volume.sharedProfile = profile;
			var haze = far.AddComponent<Haze>();
			haze.Lens = lens;
			haze.Blur = volume;
			return far;
		}

		static T Add<T>(VolumeProfile profile) where T : VolumeComponent
		{
			var component = profile.Add<T>();
			component.name = typeof(T).Name;
			AssetDatabase.AddObjectToAsset(component, profile);
			return component;
		}
	}
}
