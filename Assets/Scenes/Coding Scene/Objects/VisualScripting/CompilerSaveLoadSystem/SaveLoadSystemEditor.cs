using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(SaveLoadSystem))]

public class SaveLoadSystemEditor : Editor
{
    public override void OnInspectorGUI()
    {
        SaveLoadSystem saveLoadSystem = (SaveLoadSystem)target;
        saveLoadSystem.m_loadString = EditorGUILayout.TextField("Load", saveLoadSystem.m_loadString);
        saveLoadSystem.m_saveString = EditorGUILayout.TextField("Save", saveLoadSystem.m_saveString);

        if (GUILayout.Button("Save"))
        {
            saveLoadSystem.save();
        }
        if (GUILayout.Button("Load"))
        {
            saveLoadSystem.load();
        }
    }
}
