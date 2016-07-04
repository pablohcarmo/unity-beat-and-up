using UnityEngine;
using System.Collections;

public class enemie : MonoBehaviour {

	private	soundController	soundController;
	public	GameObject		Player;
	private	SpriteRenderer	spriteEnemie;

	void Start () {
		soundController = FindObjectOfType (typeof(soundController)) as soundController;	
		spriteEnemie = GetComponent<SpriteRenderer> ();
	}
	
	void Update () {
		Debug.Log ("Y do Player = " + Player.transform.position.y);
		Debug.Log ("Y do Enemie = " + transform.position.y);

		if (transform.position.y >= Player.transform.position.y) {
			spriteEnemie.sortingOrder = 0;
		} else {
			spriteEnemie.sortingOrder = 2;
		}
	}

	void OnTriggerEnter2D(Collider2D col) {
		if(col.tag == "Hit") {
			if(transform.position.y == Player.transform.position.y){
			soundController.playSound (soundController.soundFX.GRUNT);
				Debug.Log("Tomei dano !");}
		}
	}
}
