<<<<<<< HEAD
ï»¿using System;
=======
using System;
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputManager 
{

    public Action KeyAction = null;
    
    public void OnUpdate()
    {
<<<<<<< HEAD
        //ë¦¬ìŠ¤ë„ˆ íŒ¨í„´
        //ìž…ë ¥ ìž‡ëŠ”ì§€ ì²´í¬í•˜ê³ , ìžˆì—ˆë‹¤ë©´ ì´ë²¤íŠ¸ë¡œ ì „íŒŒ

        //ë§ˆìš°ìŠ¤ë“ , í‚¤ë³´ë“œë“  ëª¨ë“  ìž…ë ¥(anyKey) í™•ì¸
=======
        //¸®½º³Ê ÆÐÅÏ
        //ÀÔ·Â ÀÕ´ÂÁö Ã¼Å©ÇÏ°í, ÀÖ¾ú´Ù¸é ÀÌº¥Æ®·Î ÀüÆÄ

        //¸¶¿ì½ºµç, Å°º¸µåµç ¸ðµç ÀÔ·Â(anyKey) È®ÀÎ
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c
        if (Input.anyKey == false)
            return;
        if(KeyAction != null)
        {
            KeyAction.Invoke();
        }
    }
}
