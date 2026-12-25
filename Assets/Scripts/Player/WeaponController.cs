using TacticalDrill.Core;
using UnityEngine;

namespace TacticalDrill.Player
{
    public class WeaponController : MonoBehaviour
    {
        [SerializeField] private GameConfig config;
        [SerializeField] private Transform muzzle;
        [SerializeField] private Camera viewCamera;

        private float cooldown;
        private int magazine;
        private bool reloading;
        private float reloadTimer;
        private RaycastHit hit;

        public int Ammo => magazine;
        public bool IsReloading => reloading;

        private void Awake()
        {
            magazine = config.magazineSize;
        }

        private void Update()
        {
            cooldown -= Time.deltaTime;

            if (reloading)
            {
                reloadTimer -= Time.deltaTime;
                if (reloadTimer <= 0f)
                {
                    reloading = false;
                    magazine = config.magazineSize;
                }
                return;
            }

            if (MobileInput.ReloadPressed && magazine < config.magazineSize)
            {
                StartReload();
                return;
            }

            if (!MobileInput.FireHeld || cooldown > 0f) return;

            if (magazine <= 0)
            {
                StartReload();
                return;
            }

            Fire();
        }

        private void Fire()
        {
            cooldown = config.fireInterval;
            magazine--;

            Vector3 origin = viewCamera != null ? viewCamera.transform.position : transform.position;
            Vector3 direction = viewCamera != null ? viewCamera.transform.forward : transform.forward;

            if (Physics.Raycast(origin, direction, out hit, config.shootRange, config.shootMask, QueryTriggerInteraction.Ignore))
            {
                var damageable = hit.collider.GetComponentInParent<IDamageable>();
                if (damageable != null && damageable.IsAlive)
                {
                    damageable.ApplyDamage(config.weaponDamage, this);
                }
            }

            // 原型阶段使用弹道占位；正式版本替换为弹道轨迹、命中特效和音效。
            if (muzzle != null)
            {
                Debug.DrawRay(muzzle.position, direction * config.shootRange, Color.red, 0.08f);
            }
        }

        private void StartReload()
        {
            reloading = true;
            reloadTimer = config.reloadSeconds;
        }
    }
}
