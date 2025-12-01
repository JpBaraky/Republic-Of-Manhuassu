using UnityEngine;

public class PlayerWeapons : MonoBehaviour
{
    public WeaponData[] startingWeapons;

    private Weapon[] weapons;

    void Start()
    {
        weapons = new Weapon[startingWeapons.Length];

        for (int i = 0; i < startingWeapons.Length; i++)
            weapons[i] = new Weapon(startingWeapons[i], transform);
    }

    void Update()
    {
        float dt = Time.deltaTime;

        for (int i = 0; i < weapons.Length; i++)
            weapons[i].Update(dt);
    }
}
