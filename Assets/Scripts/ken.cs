using UnityEngine;
using System.Collections;

public class ken : MonoBehaviour {

	private	Animator	anime;
	private	Rigidbody2D	playerRB;
	private float		movimentoX, tempTime;
	public	float		forceJump, speed;
	public	bool		jump, walk, facingRight, grounded;
	public	LayerMask	whatIsGround;
	public	Transform	groundCheck;

	void Start () {
		playerRB = GetComponent<Rigidbody2D> ();
		anime = GetComponent<Animator> ();
	}
	
	void Update () {
		movimentoX = Input.GetAxis ("Horizontal");

		//PARÂMETROS
		anime.SetBool ("walk", walk);
		anime.SetBool ("jump", jump);
		anime.SetBool ("grounded", grounded);
		anime.SetFloat ("floatY", playerRB.velocity.y);

		//MOVIMENTOS
		grounded = Physics2D.OverlapCircle (groundCheck.position, 0.02f, whatIsGround);

		playerRB.velocity = new Vector2 (movimentoX * speed, playerRB.velocity.y);

		//FLIP
		if (movimentoX > 0 && !facingRight) { 
			Flip ();
		}
		if (movimentoX < 0 && facingRight) {
			Flip ();
		}

		if (movimentoX != 0 && grounded) {
			walk = true;
		} else {
			walk = false;
		}

		//INPUTS
		if (Input.GetButtonDown ("Jump")) {
			if(!jump && grounded){
				anime.SetBool("jump", true);
				playerRB.AddForce (new Vector2 (0, forceJump));
			}
		}

		if (jump) {
			tempTime = Time.deltaTime;
			if(tempTime >= 0.12f){
				jump = false;
				tempTime = 0;
				anime.SetBool("jump", false);
			}
		}
	}

	void Flip() {
		facingRight = !facingRight;
		Vector3 theScale = transform.localScale;
		theScale.x *= -1;
		transform.localScale = theScale;
	}
}
