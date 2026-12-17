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
        [SerializeField] private Sprite warningIcon;   // shown at the screen edge before the item arrives
        [SerializeField] private ScorePopup popupPrefab; // Nos only: the "+10" shown above the car

        private const int WarningSortingOrder = 20;    // in front of everything on the road

        private GameSession session;
        private RoadSpawner spawner;
        private SpriteRenderer spriteRenderer;
        private GameObject warning;

        public void Init(GameSession gameSession, RoadSpawner roadSpawner, bool showWarning)
        {
            session = gameSession;
            spawner = roadSpawner;
            spriteRenderer = GetComponent<SpriteRenderer>();

            if (showWarning && warningIcon != null)
            {
                warning = new GameObject(kind + "Warning");
                warning.transform.position = new Vector3(Tuning.WarningX, transform.position.y, 0f);
                SpriteRenderer icon = warning.AddComponent<SpriteRenderer>();
                icon.sprite = warningIcon;
                icon.sortingOrder = WarningSortingOrder;
            }
        }

        private void Update()
        {
            float speed = spawner != null ? spawner.ScrollSpeed : Tuning.DriveScrollSpeedStart;
            Vector3 position = transform.position;
            position.x -= speed * Time.deltaTime;
            transform.position = position;

            // The icon goes away as soon as the item itself starts to show on screen.
            if (warning != null && spriteRenderer.bounds.min.x < Tuning.ScreenRightX)
            {
                Destroy(warning);
            }

            if (position.x < Tuning.DespawnX)
            {
                Destroy(gameObject);
            }
        }

        private void OnDestroy()
        {
            if (warning != null)
            {
                Destroy(warning);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            CarController car = other.GetComponentInParent<CarController>();
            if (session == null || car == null)
            {
                return;
            }

            if (kind == Kind.Nos)
            {
                session.AddPoints(Tuning.NosPoints);
                if (popupPrefab != null)
                {
                    Vector3 above = car.transform.position + Vector3.up * Tuning.PopupHeight;
                    Instantiate(popupPrefab, above, Quaternion.identity).Show(Tuning.NosPoints);
                }
                Destroy(gameObject);
            }
            else
            {
                session.GameOver();
            }
        }
    }
}
