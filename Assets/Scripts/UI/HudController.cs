using TacticalDrill.Player;
using UnityEngine;
using UnityEngine.UI;

namespace TacticalDrill.UI
{
    public class HudController : MonoBehaviour
    {
        [SerializeField] private Text ammoText;
        [SerializeField] private Slider healthSlider;
        [SerializeField] private PlayerController player;
        [SerializeField] private WeaponController weapon;

        private void Update()
        {
            if (ammoText != null && weapon != null)
            {
                ammoText.text = weapon.IsReloading ? "RELOAD" : $"AMMO {weapon.Ammo}";
            }

            if (healthSlider != null && player != null)
            {
                healthSlider.value = player.Health;
            }
        }
    }
}
