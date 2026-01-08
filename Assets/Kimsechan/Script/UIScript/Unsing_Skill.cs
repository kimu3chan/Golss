using UnityEngine;
using UnityEngine.UI;

public class Unsing_Skill : MonoBehaviour
{
    public Skill_Put skillput;
    public Skill_Select skillselect;
    public Image[] skillImages;
    public Image background;

    private Image myImage;
    private int lastSkillNumber = 0;

    void Start()
    {
        myImage = GetComponent<Image>();

        if (myImage.sprite == null)
        {
            myImage.sprite = Resources.Load<Sprite>("Unsing_Skill");
        }
    }

    void Update()
    {
        if (!skillput.skillPressed)
            return;

        skillput.skillPressed = false;

        switch (skillput.skillnumber)
        {
            case 1:
                myImage.sprite = skillImages[0].sprite;
                background.sprite = myImage.sprite;
                break;
            case 2:
                myImage.sprite = skillImages[1].sprite;
                background.sprite = myImage.sprite;
                break;
            case 3:
                myImage.sprite = skillImages[2].sprite;
                background.sprite = myImage.sprite;
                break;
            case 4:
                myImage.sprite = skillImages[3].sprite;
                background.sprite = myImage.sprite;
                break;
            default:
                return;
        }

        skillselect.SkillSelectReload();
    }
}
