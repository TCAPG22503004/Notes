using UnityEngine;

public class enemyAttack : MonoBehaviour
{
	[SerializeField] Collider2D coll;

	void OnTriggerEnter2D(Collider2D c) {

		Debug.Log(c.name);

	}


	// called by enemyAnimate.cs
	public void SetColl(bool b) {

		coll.enabled = b;

		return;

	}
}
