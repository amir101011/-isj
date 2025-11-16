using UnityEngine;


public static class CombatSimulator
{
public static void ResolveAttack(Country attacker, Country defender, Tile target){
float atkPower = TacticalUtils.EstimatePower(attacker);
float defPower = TacticalUtils.EstimatePower(defender) + target.defense * 2;
float chance = atkPower / (atkPower + defPower + 0.001f);
float roll = Random.value;
if(roll < chance){
if(target.owner != null) target.owner.RemoveProvince(target);
target.SetOwner(attacker);
Debug.Log(attacker.countryName + " captured tile!");
} else {
attacker.Spend(5);
Debug.Log(attacker.countryName + " attack failed.");
}
}
}