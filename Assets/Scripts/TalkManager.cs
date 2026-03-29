using UnityEngine;
using TMPro;

public class TalkManager : MonoBehaviour
{
    public TextMeshProUGUI talkText;
    public TextManager textManager;
    private int textIndex = 0;
    public string talkData;

    private void Start()
    {
        Invoke("PlayTalk", 2f);
        Invoke("PlayTalk", 4f);
    }

    private void Update()
    {
        talkText.text = talkData;
    }

    public void PlayTalk()
    {
        if (textManager.GetTalk(textIndex) != null)
        {
            talkData = textManager.GetTalk(textIndex);
            textIndex++;
        }

    }
    public void BackTalk()
    {
        if (textIndex <= 1)
        {
            return;
        }
        if (textManager.GetTalk(textIndex) != null)
        {
            textIndex--;
            talkData = textManager.GetTalk(textIndex);
        }

    }
}
