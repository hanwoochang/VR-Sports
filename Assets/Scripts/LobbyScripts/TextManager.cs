using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TextManager : MonoBehaviour
{
    Dictionary<int, string > talkData;

    private void Awake()
    {
        talkData = new Dictionary<int, string>();
        GenerateData();
    }

    void GenerateData()
    {
        talkData.Add(0, new string("환영합니다."));
        talkData.Add(1, new string("오른쪽 그랩버튼으로 상호작용 할 수 있습니다."));
        talkData.Add(2, new string("본 게임은 총 3개의 게임으로 구성되어 있습니다."));
        

        talkData.Add(3, new string("첫번째 게임은 농구입니다."));
        talkData.Add(4, new string("왼쪽 조이스틱으로 이동할 수 있고"));
        talkData.Add(5, new string("오른쪽 조이스틱으로 방향을 회전시킬 수 있습니다."));
        talkData.Add(6, new string("제한시간 60초 내에 농구공을 잡아서 골대에 공을 넣는 것이 목표입니다."));
        talkData.Add(7, new string("높은 골대가 점수가 더 높으니 한번 도전해보시길 바랍니다."));

        talkData.Add(8, new string("두번째 게임은 볼링입니다."));
        talkData.Add(9, new string("본 게임은 이동과 회전이 불가능합니다."));
        talkData.Add(10, new string("총 5라운드로 구성되어 있으며, 라운드당 2번의 기회가 있습니다."));
        talkData.Add(11, new string("공을 잡아서 앞에있는 핀을 모두 쓰러뜨리는 것이 목표입니다."));
        talkData.Add(12, new string("스트라이크 성공 시 추가 점수가 있으니 도전해보시길 바랍니다."));

        talkData.Add(13, new string("세번째 게임은 사격입니다."));
        talkData.Add(14, new string("본 게임은 이동과 회전이 불가능합니다."));
        talkData.Add(15, new string("제한시간 30초 내에 최대한 많은 표적을 부수는 것이 목표입니다."));
        talkData.Add(16, new string("모든 표적을 부숴야 다음 표적이 나오니 빠르게 부수는 것이 좋겠죠?"));
        talkData.Add(17, new string("그러면 게임을 시작하도록 하겠습니다."));

        talkData.Add(18, new string("앞에있는 포탈로 이동하면 게임이 바로 시작합니다."));
        talkData.Add(19, new string("충분한 준비가 끝난 뒤 이동해주시길 바랍니다."));
        talkData.Add(20, new string("그럼 행운을 빕니다."));
        talkData.Add(21, new string(""));
        talkData.Add(22, new string(""));
        talkData.Add(23, new string(""));
        talkData.Add(24, new string(""));
        talkData.Add(25, new string(""));
        talkData.Add(26, new string(""));
        talkData.Add(27, new string(""));
        talkData.Add(28, new string(""));
        talkData.Add(29, new string(""));
        talkData.Add(30, new string(""));
        talkData.Add(31, new string("안 가시고 뭐하시는거죠?"));
        talkData.Add(32, new string("쫄?"));

    }

    public string GetTalk(int textIndex)
    {
        if (textIndex == talkData.Count)
        {           
            return null;
        }
        else
        {
            return talkData[textIndex];
        }        
    }
}
