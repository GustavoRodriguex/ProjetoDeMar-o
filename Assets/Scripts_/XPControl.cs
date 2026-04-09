using UnityEngine;
using TMPro;

public class XPControl : MonoBehaviour
{
    public static XPControl instance;

    public int currentXP = 0;
    public TextMeshProUGUI xpText;

    void Awake()
    {
        instance = this;
    }

    public void AddXP(int amount)
    {
        currentXP += amount;
        xpText.text = "XP: " + currentXP;
    }
}