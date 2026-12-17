using UnityEngine;

namespace LanternHollow
{
    // A Nos bottle or a spike strip lying on the road. It slides left with the scenery.
    // The car touching a Nos scores points; the car touching a spike strip ends the game.
    public class RoadItem : MonoBehaviour
    {
        public enum Kind
        {
            Nos,
            Spike
        }

        [SerializeField] private Kind kind;

        private GameSession session;
        private RoadSpawner spawner;

        public void Init(GameSession gameSession, RoadSpawner roadSpawner)
        {
            session = gameSession;
            spawner = roadSpawner;
        }

        private void Update()
        {
            float speed = spawner != null ? spawner.ScrollSpeed : Tuning.DriveScrollSpeedStart;
            Vector3 position = transform.position;
            position.x -= speed * Time.deltaTime;
            transform.position = position;

            if (position.x < Tuning.DespawnX)
            {
                Destroy(gameObject);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (session == null || other.GetComponentInParent<CarController>() == null)
            {
                return;
            }

            if (kind == Kind.Nos)
            {
                session.AddPoints(Tuning.NosPoints);
                Destroy(gameObject);
            }
            else
            {
                session.GameOver();
            }
        }
    }
}
