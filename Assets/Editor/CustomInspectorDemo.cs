using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(SODemo))]
public class CustomInspectorDemo : Editor
{
    public override void OnInspectorGUI()
    {
        //base.OnInspectorGUI();
        //DrawDefaultInspector();
        
        Debug.Log(Event.current);
        //MAJ de l'affichage des propriétés
        serializedObject.Update();
        
        SODemo sodemo = (SODemo)target;

        SerializedProperty lDemoName = serializedObject.FindProperty("demoName"); // récup ma propriété

        EditorGUILayout.PropertyField(lDemoName);
        
        //Application des modifications propriétés
        serializedObject.ApplyModifiedProperties();
    }
}
