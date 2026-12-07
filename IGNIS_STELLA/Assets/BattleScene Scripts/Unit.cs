using TMPro;
using UnityEngine;

public class Unit : MonoBehaviour
{
    
    public string unitname;
    public int unitlevel;

    public int damage;

    public int maxHP;
    public int currentHP;
    public int maxMP;
    public int currentMP;

    public bool TakeDamage(int dmg)
    {
        currentHP -= dmg;
        
        if(currentHP <= 0)
            return true;
        else
            return false;

    }

    public void Heal(int amount)
    {
        currentHP += amount;
    }

}
