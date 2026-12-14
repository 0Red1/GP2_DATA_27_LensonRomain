using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    #region Variables

    [SerializeField] private TMP_Text questionTxt;
    [SerializeField] private List<Button> buttons = new List<Button>();

    private static UIManager _instance;
    #endregion

    #region Properties

    public static UIManager Instance => _instance;

    #endregion

    private void Awake()
    {
        if (_instance != null)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
    }

    public void AddUi(string question)
    {
        questionTxt.text = question;
    }

    public void AddBtnLogic(QuestionData data)
    {
        for (int i = 0; i < buttons.Count; i++)
        {
            int answerNb = i; // obligé de faire ça sinon ça bug...
            buttons[i].onClick.RemoveAllListeners();
            buttons[i].onClick.AddListener(() => GoodOrBadAnswer(answerNb, data.goodAnswer));
            buttons[i].GetComponentInChildren<TMP_Text>().text = data.answers[i];
        }
    }

    private void GoodOrBadAnswer(int answerNb, int goodAnswerNb)
    {
        Debug.Log("answerNb = : " + answerNb + " et goodAnswerNb = :" + goodAnswerNb);
        if (answerNb == goodAnswerNb)
        {
            Debug.Log("Bonne réponse !");
        }
        else
        {
            Debug.Log("Mauvaise réponse...");
        }

        GameManager.Instance.isReplied = true;
    }
}