using UnityEngine;

namespace LanternHollow
{
    // While the car is being driven, drops a Nos or a spike strip into a random lane
    // just off the right of the screen. It also keeps the drive time, which sets the
    // difficulty: the longer the drive, the faster the road and the more spikes (see Difficulty).
    public class RoadSpawner : MonoBehaviour
    {
        [SerializeField] private CarController car;
        [SerializeField] private GameSession session;
        [SerializeField] private RoadItem nosPrefab;
        [SerializeField] private RoadItem spikePrefab;

        private const int FarLaneSortingOrder = 4;   // behind the car (car is 5)
        private const int NearLaneSortingOrder = 6;  // in front of the car

        private float timer = Tuning.FirstSpawnDelay;
        private float driveTime;

        // Current speed of the road, in units per second. Road items and the scenery use it.
        public float ScrollSpeed => Difficulty.ScrollSpeed(driveTime);

        // How many times faster than at the start things move now.
        public float SpeedFactor => Difficulty.SpeedFactor(driveTime);

        private void Update()
        {
            if (!car.Occupied || session.IsOver)
            {
                return;
            }

            driveTime += Time.deltaTime;

            timer -= Time.deltaTime;
            if (timer > 0f)
            {
                return;
            }
            timer = Difficulty.SpawnInterval(driveTime);

            RoadItem prefab = Random.value < Difficulty.NosChance(driveTime) ? nosPrefab : spikePrefab;
            bool farLane = Random.value < 0.5f;
            float y = farLane ? Tuning.CarLaneLeftY : Tuning.CarLaneRightY;

            // Far enough out that the item stays off screen for WarningLeadTime at the current speed.
            float spawnX = Tuning.ScreenRightX + Tuning.SpawnMargin + ScrollSpeed * Tuning.WarningLeadTime;
            bool showWarning = session.Score >= Tuning.WarningScore;

            RoadItem item = Instantiate(prefab, new Vector3(spawnX, y, 0f), Quaternion.identity, transform);
            item.GetComponent<SpriteRenderer>().sortingOrder = farLane ? FarLaneSortingOrder : NearLaneSortingOrder;
            item.Init(session, this, showWarning);
        }
    }
}
