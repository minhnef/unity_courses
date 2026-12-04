using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    private Rigidbody rb;
    private float movementX, movementY;
    public float speed=3f;

    public int count;

    public TextMeshProUGUI countText, winText;
    void Start()
    {
        if(rb==null) rb = GetComponent<Rigidbody>();
        count = 0;
        SetCountText();
        winText.gameObject.SetActive(false);
    }
    void OnMove(InputValue movementValue)
    {
        
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;


    }

    void FixedUpdate()
    {
        Vector3 moveDir = new Vector3(movementX, 0f, movementY);
        rb.AddForce(moveDir*speed);
    }
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Triggered");
        if (other.gameObject.CompareTag("PickUp"))
        {
            count++;
            other.gameObject.SetActive(false);
            SetCountText();
        }
    }

    void SetCountText()
    {
        countText.text = "Count: " + count;
        if (count >= 7)
        {
            winText.gameObject.SetActive(true);
            winText.text = "You Win!";
            Destroy(GameObject.FindWithTag("Enemy"));
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Destroy(gameObject);
            winText.gameObject.SetActive(true);
            winText.text = "You Lose!";
        }
    }
}
