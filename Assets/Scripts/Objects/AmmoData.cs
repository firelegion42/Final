using UnityEngine;

[CreateAssetMenu(fileName = "AmmoData", menuName = "Scriptable Objects/AmmoData")]
public class AmmoData : ItemData, IAmmo
{
    [SerializeField] private int _amount;

    public int Amount => _amount;
}
