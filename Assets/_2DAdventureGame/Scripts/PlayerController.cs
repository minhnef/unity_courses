using UnityEngine;

public class PlayerController : MonoBehaviour

{

	// Start is called once before the first execution of Update after the MonoBehaviour is created

	void Start()

	{

	}

	// Update is called once per frame

	void Update()

	{

	Vector2 position = transform.position;

	position.x = position.x + 0.1f;

	transform.position = position;

	}

}// using UnityEngine;

// public class PlayerController : MonoBehaviour
// {
//     private Rigidbody2D rb;
//     public float moveSpeed = 5f;

//     // Start is called once before the first execution of Update after the MonoBehaviour is created
//     void Start()
//     {
//         rb = GetComponent<Rigidbody2D>();
//     }

//     // Update is called once per frame
//     void Update()
//     {
//         float moveX = Input.GetAxis("Horizontal");
//         float moveY = Input.GetAxis("Vertical");

//         rb.linearVelocity = new Vector2(moveX * moveSpeed, moveY * moveSpeed*Time.deltaTime);
//     }
// }
