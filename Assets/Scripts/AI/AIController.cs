using System.Collections;
public float thinkDelay = 0.5f;


public float weightExpansion = 1.0f;
public float weightAttack = 1.5f;
public float weightBuild = 0.8f;
public float weightResearch = 0.6f;
public float weightDiplomacy = 0.4f;


public IEnumerator RunTurn(){
yield return new WaitForSeconds(thinkDelay);
List<AIAction> actions = GatherPossibleActions();
foreach(var a in actions) a.score = EvaluateActionUtility(a);
var best = actions.OrderByDescending(a => a.score).FirstOrDefault();
if(best != null) ExecuteAction(best);
TurnManager.Instance.EndTurn();
}


List<AIAction> GatherPossibleActions(){
var list = new List<AIAction>();
foreach(var t in country.provinces){
foreach(var n in MapUtils.GetNeighbors(t)){
if(n.owner == null) list.Add(new AIAction{ type = AIActionType.Expand, targetTile = n });
else if(n.owner != country) list.Add(new AIAction{ type = AIActionType.Attack, targetTile = n });
}
}
list.Add(new AIAction{ type = AIActionType.BuildUnit });
list.Add(new AIAction{ type = AIActionType.Research });
var neighbors = DiplomacyUtils.GetNearbyCountries(country);
foreach(var c in neighbors) list.Add(new AIAction{ type = AIActionType.Diplomacy, targetCountry = c });
return list;
}


float EvaluateActionUtility(AIAction a){
switch(a.type){
case AIActionType.Expand: return EvaluateExpand(a);
case AIActionType.Attack: return EvaluateAttack(a);
case AIActionType.BuildUnit: return weightBuild * (country.CanAfford(20) ? 1f : 0.1f);
case AIActionType.Research: return weightResearch * 0.5f;
case AIActionType.Diplomacy: return EvaluateDiplomacy(a);
default: return 0;
}
}


float EvaluateExpand(AIAction a){
float r = a.targetTile.resources; float d = a.targetTile.defense;
return weightExpansion * (r / (1 + d));
}


float EvaluateAttack(AIAction a){
float myPower = TacticalUtils.EstimatePower(country);
float enemyPower = TacticalUtils.EstimatePower(a.targetTile.owner);
float winChance = myPower / (myPower + enemyPower + 1);
float strategicValue = a.targetTile.resources + (a.targetTile.defense * 0.2f);
return weightAttack * winChance * strategicValue;
}


float EvaluateDiplomacy(AIAction a){
float relation = DiplomacyUtils.GetRelation(country, a.targetCountry);
return weightDiplomacy * (100 - Mathf.Abs(relation)) / 100f;
}


void ExecuteAction(AIAction a){
switch(a.type){
case AIActionType.Expand:
if(a.targetTile.owner==null){ a.targetTile.SetOwner(country); country.Spend(5); }
break;
case AIActionType.Attack:
CombatSimulator.ResolveAttack(country, a.targetTile.owner, a.targetTile);
break;
case AIActionType.BuildUnit:
if(country.CanAfford(20)){ country.Spend(20); TacticalUtils.SpawnUnit(country, null); }
break;
case AIActionType.Research:
// پیاده‌سازی تحقیق ساده
break;
case AIActionType.Diplomacy:
DiplomacyUtils.ProposeTreaty(country, a.targetCountry);
break;
}
}
}
}