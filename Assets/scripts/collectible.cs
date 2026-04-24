using System.Collections; 
using System.Collections.Generic; 
using UnityEngine; 

public class Collectible : MonoBehaviour { 

	public int worth = 1;

    private void OnTriggerEnter(Collider other) { 
        Debug.Log("sphere trigger"); 
        GameObject.Find("GameManager").GetComponent<GameManager>().SphereCollected(worth); 
        Destroy(gameObject); 
    } 
}