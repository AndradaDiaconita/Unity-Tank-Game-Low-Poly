using UnityEngine;

public class WeaponHighlightController : MonoBehaviour
{

    [System.Serializable]
    public class Weapon
    {
        public GameObject weaponPart; // The weapon's GameObject
        public Material highlightMaterial; // Material to use for highlighting
        [HideInInspector] public Material defaultMaterial; // Default material to revert to
    }


    public Weapon[] weapons;
    private Renderer[] weaponRenderers;


    void Start()
    {
        // Initialize renderers and store default materials
        weaponRenderers = new Renderer[weapons.Length];

        for (int i = 0; i < weapons.Length; i++)
        {
            if (weapons[i].weaponPart != null)
            {
                weaponRenderers[i] = weapons[i].weaponPart.GetComponent<Renderer>();
                if (weaponRenderers[i] != null)
                {
                    // Store the default material
                    weapons[i].defaultMaterial = weaponRenderers[i].material;
                }
            }
        }
    }


    public void HighlightWeapon(int index)
    {
        // Highlight the selected weapon and reset others
        for (int i = 0; i < weapons.Length; i++)
        {
            if (weaponRenderers[i] != null)
            {
                if (i == index)
                {
                    // Apply highlight material to selected weapon
                    weaponRenderers[i].material = weapons[i].highlightMaterial;
                }
                else
                {
                    // Revert to default material for other weapons
                    weaponRenderers[i].material = weapons[i].defaultMaterial;
                }
            }
        }
    }

}
