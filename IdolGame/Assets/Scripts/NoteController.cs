using UnityEngine;

public class NoteController : MonoBehaviour
{
    Rigidbody2D rb;

    public bool isInJudgmentZone = false;
    public bool isRemovedFromQueue = false; // 큐에서 제거되었는지 확인하는 플래그

    public Define.ComboType combo;
    public float JudgmentTime;
    public int lane;
    public float speed;

    float time = 0; //시간 재기
    float cometime = 0; //도착 시간
    float outtime = 0; //도착 시간
    float staytime = 0;//체류 시간

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
    }

    void Update()
    {
        time += Time.deltaTime;
        rb.velocity = Vector3.down * speed;

        if (Managers.Instance.리듬게임_테스트 == true)
        {
            if (Mathf.Abs(GameScene.GameTime - JudgmentTime) < Managers.Data.Valance.PerfectDiff)
                ChangeColor(Color.magenta);
/*            else if (Mathf.Abs(GameScene.GameTime - JudgmentTime) < Managers.Data.Valance.GoodDiff)
                ChangeColor(Color.yellow);*/
        }


    }

    private void OnTriggerEnter2D(Collider2D collision)
    {

        //같은 태그(바&노트)는 무시
        if (CompareTag(collision.gameObject.tag) == true)
            return;

        cometime = time;
        //Debug.Log($"{cometime} 소요");
        
        //판정 대기
        isInJudgmentZone = true;

        //디버깅 용
        if (Managers.Instance.리듬게임_테스트 == true)
        {
            //판정 대기 상태면 회색 노트로 바꾸기
            ChangeColor(Color.gray); 
        }

    }

    private void OnTriggerExit2D(Collider2D collision)
    {

        //같은 태그(바&노트)는 무시
        if (CompareTag(collision.gameObject.tag) == true)
            return;

        #region 디버깅
        outtime = time;
        staytime = outtime - cometime;
        //Debug.Log($"{staytime} 체류, 중간 초 {(staytime+ outtime)}");

        //디버깅 용
        if (Managers.Instance.리듬게임_테스트 == true)
        {
            //판정 탈출 상태면 색 바꾸기
            ChangeColor(Color.blue);

        }
        #endregion

        // 이미 큐에서 제거된 노트는 처리하지 않음 (키 입력으로 이미 처리된 경우)
        if (isRemovedFromQueue)
            return;

        //판정할 큐에서 제거 및 노트 삭제 (Miss 판정)
        GameScene.MissNoteAction.Invoke(lane);

    }

    public void ChangeColor(Color color)
    {
        gameObject.GetComponent<SpriteRenderer>().color = color;

    }
}
