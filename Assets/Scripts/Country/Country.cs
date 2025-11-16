using System.Collections.Generic;
using UnityEngine;


[RequireComponent(typeof(AI.AIController))]
public class Country : MonoBehaviour
{
public string countryName = "Country";
public int treasury = 500;
public int population = 1000;
public List<Tile> provinces = new List<Tile>();


[Header("AI")]
public bool isAI = false;
public AI.AIController aiController;


private void Awake(){
if(aiController==null) aiController = GetComponent<AI.AIController>();
if(aiController!=null) aiController.country = this;
}


public void OnNewRound(){
int income = Mathf.Max(1, provinces.Count * 5);
treasury += income;
// هزینه نگهداری و سایر رخدادها را اینجا اعمال کن
}


public void AddProvince(Tile t){
if(!provinces.Contains(t)){
provinces.Add(t);
t.owner = this;
}
}


public void RemoveProvince(Tile t){
if(provinces.Contains(t)){
provinces.Remove(t);
t.owner = null;
}
}


public bool CanAfford(int cost){
return treasury >= cost;
}


public void Spend(int amount){
treasury -= amount;
if(treasury < 0) treasury = 0;
}
}