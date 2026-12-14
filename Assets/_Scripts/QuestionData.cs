using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "newQuestionData", menuName = "ScriptableObject/QuestionData")]
public class QuestionData : ScriptableObject
{
    #region Variables
    public string question;
    public List<string> answers = new List<string>();
    public int goodAnswer = 0;
    #endregion
}
