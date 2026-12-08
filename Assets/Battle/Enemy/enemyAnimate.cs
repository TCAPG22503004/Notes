using UnityEngine;

public class enemyAnimate : MonoBehaviour
{
	public static enemyAnimate instance;

	[SerializeField] Animator animator;
	[SerializeField] enemyMovement movement;
	[SerializeField] enemyAttack attack;

	int modeHash;
	int nMode = 0;

	void Awake()
	{
		instance = this;

		modeHash = Animator.StringToHash("mode");
	}

	// run
	public void StartRun() {

		if (nMode != 0) return;
		nMode = 1;

		animator.SetInteger(modeHash, nMode);

		return;
	}

	public void EndRun() {
	
		if (nMode != 1) return;
		nMode = 0;

		EndAnimate();

		return;
	}


	// attack
	public void StartAttack() {
		
		if (nMode != 0) return;
		nMode = 2;

		animator.SetInteger(modeHash, nMode);

		return;
	}

	public void StartColl() {

		attack.SetColl(true);

		return;
	}

	public void EndAttack() {

		if (nMode != 2) return;
		nMode = 0;

		EndAnimate();

		return;
	}
	

	// end
	public void EndAnimate() {

		nMode = 0;

		animator.SetInteger(modeHash, nMode);

		movement.canMove = true;
		movement.isAttacking = false;

		attack.SetColl(false);

		return;
	}
}
