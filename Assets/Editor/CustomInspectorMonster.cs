using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(Monster))]
public class CustomInspectorMonster : Editor
{
    #region Variables
    private Element _TestElement = Element.Fire;
    private int _TestPower = 100;
    #endregion
    
    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        SerializedProperty lMonsterName = serializedObject.FindProperty("monsterName");
        SerializedProperty lIcon = serializedObject.FindProperty("icon");
        SerializedProperty lLife= serializedObject.FindProperty("life");
        SerializedProperty lAttack= serializedObject.FindProperty("attack");
        
        if (string.IsNullOrWhiteSpace(lMonsterName.stringValue))
        {
            EditorGUILayout.HelpBox("Le monstre n'a pas de nom", MessageType.Warning);
        }
        
        EditorGUILayout.PropertyField(lMonsterName);
        EditorGUILayout.PropertyField(lIcon);
        SpritePreview.Draw(lIcon.objectReferenceValue as Sprite);
        EditorGUILayout.PropertyField(lLife);
        EditorGUILayout.PropertyField(lAttack);
        
        //2eme paramètre "true" permet de dessiner les éléments dans le tableau
        EditorGUILayout.PropertyField(serializedObject.FindProperty("resistances"), true);
        
        serializedObject.ApplyModifiedProperties();
        
        Monster lMonster = (Monster)target; // cast
        
        EditorGUILayout.Space();
        
        EditorGUILayout.LabelField("Simulateur de dégâts", EditorStyles.boldLabel);

        _TestElement = (Element)EditorGUILayout.EnumPopup("Elément de l'attaque", _TestElement);
        _TestPower = EditorGUILayout.IntSlider("Puissance", _TestPower, 1, 500);

        int lDamage = lMonster.GetDamageTaken(_TestElement, _TestPower);
        
        //Récupére le rectangle d'une ligne
        Rect lBarRect = EditorGUILayout.GetControlRect();
        
        EditorGUI.ProgressBar(lBarRect, lDamage/ (float)_TestPower, "Dégât reçu " + lDamage + " / " + _TestPower);

        if (GUILayout.Button("Valeurs par défaut")) ResetToDefault((Monster)target);
    }

    private void ResetToDefault(Monster pMonster)
    {
        Undo.RecordObject(pMonster, "Valeurs par défaut du monstre");

        pMonster.life = Monster.defaultLife;
        pMonster.attack = Monster.defaultAttack;
        pMonster.resistances = new Resistance[0];
        
        EditorUtility.SetDirty(pMonster);
        
        Debug.Log("ResetToDefault");
    }

    public override bool HasPreviewGUI()
    {
        return true;
    }

    public override GUIContent GetPreviewTitle()
    {
        return new GUIContent("titre");
    }
}
