using TMPro;

using UnityEngine;

public class Scoreboard : MonoBehaviour {
	[SerializeField] private TMP_Text scoresTitle;
	
	private int _scores;
	
	private void Update()
		=> scoresTitle.text = $"ОЧКИ: {_scores:0000}";
	
	public void ScoresUp()
		=> ++_scores;

	public int GetScores()
		=> _scores;
}