using UnityEngine;

public class playerAttack : MonoBehaviour
{
	public static playerAttack instance;

	[SerializeField] Collider2D coll;

	[System.NonSerialized] public bool canAttack = true;

	void Awake() {
		instance = this;
	}

	void Update() {

		if (canAttack && Input.GetMouseButtonDown(0)) {
			canAttack = false;
			playerAnimate.instance.Attack();
		}

	}

	void OnTriggerEnter2D(Collider2D c) {

		Debug.Log(c.name);

	}


	// called by playerAnimate.cs
	public void StartAttack() {

		coll.enabled = true;

		canAttack = true;

		return;

	}

	public void EndAttack() {

		coll.enabled = false;
	
		if (canAttack) playerAnimate.instance.EndAnimate();

		return;
	
	}
}
