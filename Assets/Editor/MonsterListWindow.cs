using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class MonsterListWindow : EditorWindow
{
    #region Variables
    const string MONSTER_FOLDER_PATH = "Assets/_Scripts/ScriptableObject/Monsters";
    
    private List<Monster> _monsters = new List<Monster>();
    private Monster _selected;
    private Editor _selectedEditor;
    #endregion
    
    [MenuItem("Tools/Monster List")]
    static void Open()
    {
        GetWindow<MonsterListWindow>("Monsters");
    }

    private void OnEnable()
    {
        Reload();
    }

    private void OnDisable()
    {
        
    }

    private void OnProjectChange()
    {
        Reload();
        Repaint();
    }

    private void Reload()
    {
        _monsters.Clear();

        foreach (string lGUID in AssetDatabase.FindAssets("t:Monster"))
        {
            Monster lMonster = AssetDatabase.LoadAssetAtPath<Monster>(AssetDatabase.GUIDToAssetPath(lGUID));
            
            if(lMonster != null) _monsters.Add(lMonster);
        }
    }

    private void OnGUI()
    {
        GUILayout.Label("Mes monstres");
        
        EditorGUILayout.Space();

        foreach (Monster lMonster in _monsters)
        {
            string lLabel = string.IsNullOrWhiteSpace(lMonster.name) ? "(Sans nom)" + lMonster.name : lMonster.name;
            bool lIsSelected = lMonster == _selected;
            bool lClicked = GUILayout.Toggle(lIsSelected, lLabel, "Button");
            
            if (lClicked && !lIsSelected) SelectMonster(lMonster);
            //Toggle
            EditorGUILayout.LabelField(lLabel);
            //affiche les monstres
        }
    }

    private void SelectMonster(Monster pMonster)
    {
        _selected = pMonster;
        
        Editor.CreateCachedEditor(pMonster, null, ref _selectedEditor);
    }
}
