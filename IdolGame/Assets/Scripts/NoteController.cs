using UnityEngine;

public class NoteController : MonoBehaviour
{
    Rigidbody2D rb;
    float speed = 3f;

    bool isInJudgmentZone = false;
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
        if ( CompareTag(collision.gameObject.tag) == false)
        { 
            Debug.Log($"{time} 소요");

            //판정 대기
            isInJudgmentZone = true;

            //디버깅 용
            if (RythmGameScene.Test == true)
            {
                gameObject.GetComponent<SpriteRenderer>().color = Color.gray;
                //판정 대기 상태면 회색 노트로 바꾸기
            }

            Destroy(rb.gameObject, 1f);
        }

    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        //판정 대상 탈출
        isInJudgmentZone = false;

        //디버깅 용
        if (RythmGameScene.Test == true)
        {
            gameObject.GetComponent<SpriteRenderer>().color = Color.white;
            //판정 대기 상태면 흰색 노트로 바꾸기
        }
    }

}
