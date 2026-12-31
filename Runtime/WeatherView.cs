using UnityEngine;

namespace ITKamianets.Engine.Street
{
	/// <summary>What falls from the sky.</summary>
	public enum Fall { Nothing, Rain, Snow }

	/// <summary>Rain and snow around the building, never inside: the room has no roof only for the camera.</summary>
	public sealed class WeatherView : MonoBehaviour
	{
		public Transform[] Rain = new Transform[0];
		public Transform[] Snow = new Transform[0];
		/// <summary>White ground in winter.</summary>
		public GameObject Cover;

		const float Top = 9f;
		Fall _fall;

		void Awake() => Show(Fall.Nothing, false);

		/// <param name="white">Snow lies on the ground.</param>
		public void Show(Fall fall, bool white)
		{
			if (Cover != null && Cover.activeSelf != white) Cover.SetActive(white);
			if (_fall == fall && Rain.Length > 0 && Rain[0].gameObject.activeSelf == (fall == Fall.Rain)) return;
			_fall = fall;
			foreach (var drop in Rain) drop.gameObject.SetActive(fall == Fall.Rain);
			foreach (var flake in Snow) flake.gameObject.SetActive(fall == Fall.Snow);
		}

		void Update()
		{
			if (_fall == Fall.Rain) Move(Rain, 11f, 0f);
			else if (_fall == Fall.Snow) Move(Snow, 1.3f, 0.4f);
		}

		static void Move(Transform[] things, float speed, float sway)
		{
			for (var i = 0; i < things.Length; i++)
			{
				var place = things[i].localPosition;
				place.y = Top - Mathf.Repeat(Time.time * speed * (0.85f + i % 7 * 0.05f) + i * 1.37f, Top);
				if (sway > 0f) place.x += Mathf.Sin(Time.time + i) * sway * Time.deltaTime;
				things[i].localPosition = place;
			}
		}
	}
}
