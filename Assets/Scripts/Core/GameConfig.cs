using UnityEngine;

namespace TacticalDrill.Core
{
    [CreateAssetMenu(menuName = "Tactical Drill/Game Config", fileName = "GameConfig")]
    public class GameConfig : ScriptableObject
    {
        [Header("World")]
        public Vector2Int mapSizeMeters = new Vector2Int(1000, 1000);
        public float chunkSizeMeters = 100f;
        public int treeDensityPerChunk = 12;
        public int rockCountPerChunk = 5;

        [Header("Player")]
        public float walkSpeed = 4.2f;
        public float sprintSpeed = 6.2f;
        public float maxHealth = 100f;
        public float weaponDamage = 18f;
        public float fireInterval = 0.18f;
        public int magazineSize = 30;
        public float reloadSeconds = 1.6f;
        public float shootRange = 120f;
        public LayerMask shootMask;

        [Header("AI")]
        public float aiHealth = 80f;
        public float aiDamage = 12f;
        public float aiDetectRange = 35f;
        public float aiAttackRange = 28f;
        public float aiPatrolSpeed = 2.2f;
        public float aiChaseSpeed = 4.5f;
    }
}
