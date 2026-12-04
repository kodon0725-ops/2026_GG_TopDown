using UnityEngine;
using TMPro;
public class Inventory : MonoBehaviour
{
    public int keys = 0;
    public TMP_Text keyText;
    public void AddKey()
    {
        keys += 1;
        keyText.text = "열쇠 " + keys;
    }
    void Start()   // 이 함수를 새로 추가
    {
        keys = GameData.keys;
        GameData.keys = keys;
        keyText.text = "열쇠 " + keys;
    }

}

