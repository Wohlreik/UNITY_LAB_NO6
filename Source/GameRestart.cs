using UnityEngine;
using UnityEngine.SceneManagement;

public class GameRestart : MonoBehaviour {
	public void Restart() {
		Time.timeScale = 1F;
		SceneManager.LoadScene(SceneManager.GetActiveScene().name);
	}
}