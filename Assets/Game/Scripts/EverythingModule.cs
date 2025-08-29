using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EverythingModule : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

/*
    1. Hero moves
    2. Hero stops to attack the enemies
    2.1. Enemies either shoot projectiles or move towards hero
    2.2. When getting close enough to the hero, enemy starts attacking
    3. After defeating the enemies pause and show level up selections
    4. Start moving again

    temporal projectile considerations
    curve the trajectory
    determine where projectile should end depending on current enemy position
    (for enemy projectiles, simply shoot player position)
    deal damage when projectile arrives
*/