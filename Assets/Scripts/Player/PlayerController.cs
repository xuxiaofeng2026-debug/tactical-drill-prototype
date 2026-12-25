using TacticalDrill.Core;
using UnityEngine;

namespace TacticalDrill.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour, IDamageable
    {
        [SerializeField] private GameConfig config;
        [SerializeField] private Transform cameraPivot;
        [SerializeField] private float gravity = -20f;

        private CharacterController controller;
        private Vector3 velocity;
        private float health;
        private bool alive = true;

        public bool IsAlive => alive;
        public float Health => health;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            health = config != null ? config.maxHealth : 100f;
        }

        private void Update()
        {
            if (!alive) return;

            Vector2 moveInput = MobileInput.MoveAxis;
            bool sprint = MobileInput.SprintPressed;

            Vector3 move = new Vector3(moveInput.x, 0f, moveInput.y);
            move = Vector3.ClampMagnitude(move, 1f);

            if (cameraPivot != null)
            {
                move = cameraPivot.TransformDirection(move);
                move.y = 0f;
                move.Normalize();
            }

            float speed = sprint ? config.sprintSpeed : config.walkSpeed;
            controller.Move(move * speed * Time.deltaTime);

            velocity.y += gravity * Time.deltaTime;
            controller.Move(velocity * Time.deltaTime);

            if (move.sqrMagnitude > 0.01f)
            {
                Quaternion target = Quaternion.LookRotation(move, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, target, 12f * Time.deltaTime);
            }
        }

        public void ApplyDamage(float damage, object source)
        {
            if (!alive) return;
            health -= damage;
            if (health <= 0f)
            {
                health = 0f;
                alive = false;
                gameObject.SetActive(false);
            }
        }
    }
}
