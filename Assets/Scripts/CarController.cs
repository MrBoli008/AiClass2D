using UnityEngine;
using UnityEngine.InputSystem;

namespace LanternHollow
{
    // The car waits on the road. When the player walks close enough, the player gets in
    // (the player object is hidden) and the car takes the controls:
    // W moves to the left lane (far side of the road), S to the right lane (near side).
    public class CarController : MonoBehaviour
    {
        [SerializeField] private GameObject player;
        [SerializeField] private RoadSpawner spawner;   // lane changes speed up with the road

        private InputAction leftLaneAction;
        private InputAction rightLaneAction;
        private float targetY;
        private bool occupied;

        public bool Occupied => occupied;

        private void Awake()
        {
            leftLaneAction = new InputAction("LeftLane", InputActionType.Button, "<Keyboard>/w");
            rightLaneAction = new InputAction("RightLane", InputActionType.Button, "<Keyboard>/s");
            targetY = transform.position.y;
        }

        private void OnDisable()
        {
            leftLaneAction.Disable();
            rightLaneAction.Disable();
        }

        private void OnDestroy()
        {
            leftLaneAction.Dispose();
            rightLaneAction.Dispose();
        }

        private void Update()
        {
            if (!occupied)
            {
                if (PlayerIsClose())
                {
                    Enter();
                }
                return;
            }

            // Paused or game over: ignore the keys so nothing is queued for later.
            if (Time.timeScale == 0f)
            {
                return;
            }

            if (leftLaneAction.WasPressedThisFrame())
            {
                targetY = Tuning.CarLaneLeftY;
            }
            else if (rightLaneAction.WasPressedThisFrame())
            {
                targetY = Tuning.CarLaneRightY;
            }

            Vector3 position = transform.position;
            float speedFactor = spawner != null ? spawner.SpeedFactor : 1f;
            position.y = Mathf.MoveTowards(position.y, targetY, Tuning.CarLaneChangeSpeed * speedFactor * Time.deltaTime);
            transform.position = position;
        }

        private bool PlayerIsClose()
        {
            if (player == null || !player.activeInHierarchy)
            {
                return false;
            }
            return Mathf.Abs(player.transform.position.x - transform.position.x) <= Tuning.CarEnterDistance;
        }

        private void Enter()
        {
            occupied = true;
            player.SetActive(false);

            // Start driving in whichever lane is closest to where the car was parked.
            float y = transform.position.y;
            targetY = Mathf.Abs(y - Tuning.CarLaneLeftY) <= Mathf.Abs(y - Tuning.CarLaneRightY)
                ? Tuning.CarLaneLeftY
                : Tuning.CarLaneRightY;
            leftLaneAction.Enable();
            rightLaneAction.Enable();
        }
    }
}
