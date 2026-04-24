using System.Collections; 
using System.Collections.Generic; 
using UnityEngine; 
using TMPro; 

public class GameManager : MonoBehaviour { 

	bool timerStopped = false;
    int score = 0; 
	
    public TMP_Text scoretxt; 
    public TMP_Text timetxt; 
    public TMP_Text wintxt; 
	
	public int scoreGoal = 7;
	public string youWinString = "YOU WIN!";
	
	float timer = 0;
	public float timeLimit = 60;
	
	bool lost = false;

    private void Start() { 
        wintxt.text = ""; 
        scoretxt.text = "Score: 0"; 
        timetxt.text = "Time: 0"; 
    } 

    private void Update() { 
		
		if (lost) return;
		
		if (!timerStopped) {
			timer += Time.deltaTime;
			if (timer >= timeLimit) {
				wintxt.text = "TIME'S UP!";
				lost = true;
			}
		}
		
		string timeStr = ((int)timer).ToString();
        timetxt.text = "Time: " + timeStr; 
		
    } 
	
    public void SphereCollected(int worth) { 
		
		if (lost) return;
		
        score += worth; 
        scoretxt.text = "Score: " + score; 
		if (score >= scoreGoal) {
			wintxt.text = youWinString; 
			timerStopped = true;
		}
    } 

} 