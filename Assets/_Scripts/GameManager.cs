using System;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    #region Variables
    public event Action OnPlayerAnswer;

    [SerializeField] private List<QuestionData> questionDatas = new List<QuestionData>();
    [SerializeField] private int _currentQuestion = 0;
    public bool isReplied = false;

    private static GameManager _instance;
    #endregion

    public static GameManager Instance => _instance;


    private void Awake()
    {
        if (_instance != null)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameLoop();
    }

    // Update is called once per frame
    void Update()
    {
        if (isReplied)
        {
            _currentQuestion++;
            
            if (_currentQuestion > questionDatas.Count)
            {
                Debug.Log("Partie terminé !");
                return;
            }
            
            GameLoop();
            isReplied = false;
        }
    }

    void GameLoop()
    {
        UIManager.Instance.AddUi(questionDatas[_currentQuestion].question);
        UIManager.Instance.AddBtnLogic(questionDatas[_currentQuestion]);
    }
}