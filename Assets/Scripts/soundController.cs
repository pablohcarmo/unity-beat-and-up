using UnityEngine;
using System.Collections;

public class soundController : MonoBehaviour {

	public enum soundFX {
		GRUNT, HOOK, JAB, JUMP, WOOSH,
	}

	public			AudioClip		Grunt, Hook, Jab, Jump, Woosh;
	public			AudioSource		audio;
	public static	soundController instance;

	void Start () {
		audio = GetComponent<AudioSource> ();
		instance = this;
	}

	public static void playSound(soundFX currentSound)
	{
		switch (currentSound) {
		case soundFX.GRUNT:
			instance.audio.PlayOneShot (instance.Grunt);
			break;

		case soundFX.HOOK:
			instance.audio.PlayOneShot (instance.Hook);
			break;

		case soundFX.JAB:
			instance.audio.PlayOneShot (instance.Jab);
			break;

		case soundFX.JUMP:
			instance.audio.PlayOneShot (instance.Jump);
			break;

		case soundFX.WOOSH:
			instance.audio.PlayOneShot (instance.Woosh);
			break;
		}
	}
}
