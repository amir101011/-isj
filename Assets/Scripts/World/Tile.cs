using UnityEngine;


public class Tile : MonoBehaviour
{
public int x,y;
public Country owner;
public int defense = 1;
public int resources = 1;


public void SetOwner(Country c){
if(owner != null) owner.RemoveProvince(this);
owner = c;
if(c != null) c.AddProvince(this);
}
}