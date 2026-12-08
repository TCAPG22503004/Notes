using UnityEngine;

public class enemyMovement : MonoBehaviour 
{
	[SerializeField] Rigidbody2D rb;
	[SerializeField] SpriteRenderer sr;
	[SerializeField] Parameter enemyParameter, playerParameter;
	[SerializeField] enemyAnimate anim;

	Transform player;
	Vector2 v = new Vector2(0, 0);
	public bool canMove = true;
	public bool isAttacking = false;
	float playerBoxSize, enemyBoxSize;
	Quaternion qLeft = new Quaternion(0, -1, 0, 0);
	Quaternion qRight = new Quaternion(0, 0, 0, 1);

	void Start()
	{
		player = GameObject.FindWithTag("Player").transform;

		playerBoxSize = player.gameObject.GetComponent<BoxCollider2D>().size.x;
		enemyBoxSize = this.gameObject.GetComponent<BoxCollider2D>().size.x;
	}

	void FixedUpdate()
	{
		sr.sortingOrder = (int)(-10 * rb.position.y - 1);

		if (canMove) Movement();
		SetBool();
	}

	void Movement() {

		// values
		float x = rb.position.x;
		float y = rb.position.y;
		float px = player.position.x;
		float py = player.position.y;
		float dx = 0;
		float dy = 0;
		float delta = enemyParameter.speed * Time.fixedDeltaTime;

		// set dx
		float d = enemyParameter.attackRange * 0.9f;
		if (x < px) d *= -1;
		float x2 = px + d;

		if (System.Math.Abs(x2 - x) > 0.01f) {
			dx = delta;
			if (x2 < x) dx *= -1;
		}
		
		// set dy
		int n = System.Math.Abs(enemyParameter.lane - playerParameter.lane);
		if (n != 0) {
			bool b1 = ((px + playerBoxSize / 2) < (x - enemyBoxSize / 2));
			bool b2 = ((px - playerBoxSize / 2) > (x + enemyBoxSize / 2));

			if ((b1 || b2) || (n > 1)) {
				dy = delta;
				if (y > py) dy *= -1;
			}
		}

		// movement
		Common.SetPosAndLane(ref x, ref y, ref enemyParameter, dx, dy, delta);
		v.x = x;
		v.y = y;
		rb.MovePosition(v);

		// miscellaneous
		Other(dx, dy);

		return;
	}


	void SetBool() {

		// attacking
		if (isAttacking) {
			canMove = false;
			return;
		}

		// lane
		if (System.Math.Abs(rb.position.y - player.position.y) > 0.001f) {
			canMove = true;
			return;
		}

		// distance
		v.x = player.position.x;
		v.y = player.position.y;

		float d1 = (rb.position - v).sqrMagnitude;
		float d2 = enemyParameter.attackRange * enemyParameter.attackRange;

		canMove = (d1 >= d2);

		// start attack
		if (!canMove) {
			bool b = (this.transform.position.x > player.position.x);
			this.transform.rotation = b ? qLeft : qRight;

			isAttacking = true;
			anim.StartAttack();
		}

		return;
	}

	
	void Other(float dx, float dy) {

		// rotate
		if (dx > 0) {
			this.transform.rotation = qRight;
		}
		else if (dx < 0) {
			this.transform.rotation = qLeft;
		}
/*

		// animate
		if (dx != 0 || dy != 0) {
			playerAnimate.instance.StartRun();
		}
		else {
			playerAnimate.instance.EndRun();
		}
*/
		return;

	}

}
