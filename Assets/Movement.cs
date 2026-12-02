using UnityEngine;

public class Movement : MonoBehaviour
{
    private Rigidbody2D rigid;
    
    public float speed = 1f;
    private float h;

    // Start is called before the first frame update
    void Start()
    {
        rigid = this.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        h = Input.GetAxisRow("Horizontal");
    }

    private void FixedUpdate()
    {
        rigid.velocity = new Vector2(speed * h, rigid.velocity.y);
    }
}
