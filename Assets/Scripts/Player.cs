using UnityEngine;
using System.Collections;

public class Player : MonoBehaviour {

	private	soundController	soundController;
	private	Rigidbody2D		playerRB;
	private	Animator		anime;
	private	float			movimentoX, movimentoY, posY, Y, tempTime;

	public	Transform		groundCheck;
	public	LayerMask		whatIsGround;
	public	float			forceJump, speed;
	public	bool			walk, grounded, jump, facingRight, punch;
	public	GameObject		hand;

	void Start () {
		soundController = FindObjectOfType (typeof(soundController)) as soundController;
		playerRB = GetComponent<Rigidbody2D> ();
		anime = GetComponent<Animator> ();
	}

	void Update () {
//		INPUTS
		if (!punch) {
			movimentoX = Input.GetAxis ("Horizontal");
			movimentoY = Input.GetAxis ("Vertical");
		}

//		PARÂMETROS
		anime.SetBool ("walk", walk);
		anime.SetBool ("jump", jump);
		anime.SetBool ("grounded", grounded);
		anime.SetBool ("punch", punch);

//		MOVIMENTOS
		grounded = Physics2D.OverlapCircle (groundCheck.position, 0.02f, whatIsGround);
		if (!grounded) {
			playerRB.gravityScale = 1;
		} else if(!jump && grounded) {
			playerRB.gravityScale = 0;
		}
	
		if (!jump && grounded) {
			playerRB.velocity = new Vector2 (movimentoX * speed, movimentoY * speed);
		}

		if (jump) {
			Y = transform.position.y;
			if(Y <posY) {
				playerRB.gravityScale = 0;
				jump = false;
			}
		}

//		* FLIP:
		if (movimentoX > 0 && !facingRight) { 
			Flip ();
		}
		if (movimentoX < 0 && facingRight) {
			Flip ();
		}
//		* ANDAR:
		if (movimentoX != 0 || movimentoY != 0) {
			walk = true;
		} else {
			walk = false;
		}

//		* INPUTS:
		if (Input.GetButtonDown ("Punch") && !punch && !jump) {
			soundController.playSound (soundController.soundFX.WOOSH);
			punch = true;
			playerRB.velocity = new Vector2(0,0);
			movimentoX = 0;
			movimentoY = 0;
			walk = false;
		}
		if (punch) {
			tempTime += Time.deltaTime;
			if(tempTime >= 0.1f) {
				hand.SetActive(true);
			}
			if(tempTime >= 0.3f) {
				punch = false;
				tempTime = 0;
				hand.SetActive(false);
			}
		}

		if (Input.GetButtonDown ("Jump") && !jump && !punch) {
			soundController.playSound (soundController.soundFX.JUMP);
			posY = transform.position.y;
			playerRB.gravityScale = 1;
			playerRB.velocity = new Vector2(playerRB.velocity.x, 0);
			playerRB.AddForce (new Vector2 (0, forceJump));
			jump = true;
		}
	}

	void Flip() {
		facingRight = !facingRight;
		Vector3 theScale = transform.localScale;
		theScale.x *= -1;
		transform.localScale = theScale;
	}

	void OnTriggerEnter2D(Collider2D col) {
		switch(col.tag) {
		case "Enemie":
			soundController.playSound (soundController.soundFX.JAB);
			break;
		}
	}
}
