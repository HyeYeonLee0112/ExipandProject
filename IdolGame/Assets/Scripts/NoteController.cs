using UnityEngine;

public class NoteController : MonoBehaviour
{
    Rigidbody2D rb;
    float speed = 2f;

    float time = 0;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

    }

    void Update()
    {
        time += Time.deltaTime;
        rb.velocity = Vector3.down * speed;

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //다른 태그(바&노트)면 노트 삭제
        if( CompareTag(collision.gameObject.tag) == false)
        {
            Destroy(rb.gameObject, 0.3f);
            //Debug.Log($"{time} 소요");
        }

    }

}
