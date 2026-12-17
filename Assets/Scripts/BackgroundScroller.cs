using UnityEngine;

namespace LanternHollow
{
    // Slides the background tiles to the left while someone is driving the car,
    // so the parked camera makes it look like the car is moving.
    // Tiles sit side by side; a tile that leaves the screen on the left jumps to the right end.
    public class BackgroundScroller : MonoBehaviour
    {
        [SerializeField] private CarController car;
        [SerializeField] private RoadSpawner spawner;     // gives the current road speed
        [SerializeField] private SpriteRenderer[] tiles;  // same width, placed left to right

        private float tileWidth;

        private void Awake()
        {
            tileWidth = tiles[0].bounds.size.x;
        }

        private void Update()
        {
            if (car == null || !car.Occupied)
            {
                return;
            }

            float speed = spawner != null ? spawner.ScrollSpeed : Tuning.DriveScrollSpeedStart;
            float step = speed * Time.deltaTime;
            foreach (SpriteRenderer tile in tiles)
            {
                Vector3 position = tile.transform.position;
                position.x -= step;
                if (position.x <= -tileWidth)
                {
                    position.x += tileWidth * tiles.Length;
                }
                tile.transform.position = position;
            }
        }
    }
}
