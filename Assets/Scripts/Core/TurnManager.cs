using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class TurnManager : MonoBehaviour
{
public static TurnManager Instance;
public int currentTurn = 1;
public int currentPlayerIndex = 0;
public List<Country> players = new List<Country>();


private void Awake(){
if(Instance == null) Instance = this;
else Destroy(gameObject);
}


private void Start(){
// به صورت دستی یا از GameState بارگذاری کن
OnNewRound();
}


public void EndTurn(){
currentPlayerIndex++;
if(currentPlayerIndex >= players.Count){
currentPlayerIndex = 0;
currentTurn++;
OnNewRound();
}
OnPlayerTurnChanged();
}


void OnNewRound(){
Debug.Log("Round "+currentTurn+" started.");
foreach(var c in players){
c.OnNewRound();
}
}


void OnPlayerTurnChanged(){
Debug.Log("Player turn: " + currentPlayerIndex);
var p = GetCurrentPlayer();
if(p != null && p.isAI){
StartCoroutine(p.aiController.RunTurn());
}
}


public Country GetCurrentPlayer(){
if(players.Count==0) return null;
return players[currentPlayerIndex];
}
}