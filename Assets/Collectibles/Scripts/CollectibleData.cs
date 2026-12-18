using UnityEngine;

// Données d'un collectible, stockées dans un asset.
// Clic droit dans le Project > Create > Platformer > Collectible Data
[CreateAssetMenu(fileName = "NewCollectible", menuName = "Platformer/Collectible Data")]
public class CollectibleData : ScriptableObject
{
    public int value = 1;
    public AudioClip pickupSound;
}
