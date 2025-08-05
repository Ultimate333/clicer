using UnityEngine;
using UnityEngine.SceneManagement;
[RequireComponent (typeof(Rigidbody2D),typeof(BoxCollider2D))]

public class script : MonoBehaviour
{
    [Header("Move Player")]
    [SerializeField][Range(0,10)]  private float _speed = 5f;
    [Space(20)]
    [Header("Jump Player")]
    [SerializeField][Range(0,10)]  private float _jump = 10f;
    [Header("Input Speed")]
    private float _input;
    [Header("Rigidbody2D")]
    private Rigidbody2D _rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        if(_rb == null)
        {
            return;
            Debug.LogError("No Rigidbody2D ");
        }
    }

    // Update is called once per frame
    void Update()
    {
       _input = Input.GetAxisRaw("Horizontal");
    }
    private void FixedUpdate()
    {
        _rb.velocity = new Vector2(_input * _speed, _rb.velocity.y);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Coin")){
            Destroy(collision.gameObject);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Die();
        }
    }
    void Die()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
