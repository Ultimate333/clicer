using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]

public class testreviu : MonoBehaviour
{
    [Header("Player Settings")]
  [SerializeField] float speed = 5f;
    public Joystick joystick;
    public float rotationSpeed = 10f;

    Rigidbody2D rb;
    Vector2 moveDirection;

    void Start() => rb = GetComponent<Rigidbody2D>();

    void Update()
    {
        moveDirection = new Vector2(joystick.Horizontal, joystick.Vertical);

        if (moveDirection.magnitude > 0.1f)
        {
            // ������������ ���� �������� � �������� � ������������ � �������
            float targetAngle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;

            // ������� ������� �������
            Quaternion targetRotation = Quaternion.Euler(0, 0, targetAngle);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }

    void FixedUpdate() => rb.linearVelocity = moveDirection * speed;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("obj"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        if (collision.gameObject.CompareTag("Door"))
        {
            SceneManager.LoadScene(+1);
        }
    }
}