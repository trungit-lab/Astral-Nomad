using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using TMPro;

public static class SourceUIExport
{
    [Serializable] public class Document { public List<Panel> panels = new List<Panel>(); }
    [Serializable] public class Panel { public string asset; public List<Node> nodes = new List<Node>(); public List<Role> roles = new List<Role>(); }
    [Serializable] public class Role { public string name; public int node; }
    [Serializable] public class Node { public int parent; public string name; public bool active; public Vector3 position, scale; public Quaternion rotation; public Vector2 anchorMin, anchorMax, pivot, size, anchoredPosition; public List<Visual> visuals = new List<Visual>(); }
    [Serializable] public class Visual { public string type, json; public List<Reference> references = new List<Reference>(); }
    [Serializable] public class Reference { public string property, guid, asset; public long localId; }
    static bool VisualType(Component c) => c is UnityEngine.UI.Graphic || c is UnityEngine.UI.LayoutGroup || c is UnityEngine.UI.LayoutElement || c is UnityEngine.UI.ContentSizeFitter || c is UnityEngine.UI.Mask || c is UnityEngine.UI.RectMask2D || c is CanvasGroup;
    public static void Run()
    {
        var document = new Document();
        foreach (var path in new[] {"Assets/Prefabs/UI/HomePanel/InGamePanel.prefab", "Assets/Prefabs/UI/HomePanel/OpenPanel.prefab", "Assets/Prefabs/UI/Setting/SettingPanel.prefab", "Assets/Prefabs/UI/Map/MapPanel.prefab", "Assets/Prefabs/UI/Upgrade/UpgradePanel.prefab", "Assets/_WorkSpace/Prefabs/UI/LevelUp/PanelLevelUp.prefab", "Assets/Prefabs/UI/EndGame/WinPanel.prefab", "Assets/Prefabs/UI/EndGame/LosePanel.prefab"})
        {
            var root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                var panel = new Panel { asset = path };
                var transforms = root.GetComponentsInChildren<Transform>(true);
                var indexes = new Dictionary<Transform,int>();
                for(int i=0;i<transforms.Length;i++) indexes.Add(transforms[i],i);
                foreach(var t in transforms)
                {
                    var n = new Node { parent=t==root.transform?-1:indexes[t.parent], name=t.name, active=t.gameObject.activeSelf, position=t.localPosition, rotation=t.localRotation, scale=t.localScale };
                    var r=t as RectTransform;
                    if(r!=null) { n.anchorMin=r.anchorMin; n.anchorMax=r.anchorMax; n.pivot=r.pivot; n.size=r.sizeDelta; n.anchoredPosition=r.anchoredPosition; }
                    foreach(var c in t.GetComponents<Component>())
                    {
                        if(c==null || !VisualType(c)) continue;
                        var visual=new Visual { type=c.GetType().FullName, json=EditorJsonUtility.ToJson(c) };
                        var p=new SerializedObject(c).GetIterator();
                        while(p.Next(true)) if(p.propertyType==SerializedPropertyType.ObjectReference && p.name!="m_Script" && p.name!="m_GameObject")
                        {
                            var value=p.objectReferenceValue;
                            var reference=new Reference {property=p.propertyPath};
                            if(value!=null && AssetDatabase.TryGetGUIDAndLocalFileIdentifier(value,out string guid,out long id)) { reference.guid=guid; reference.localId=id; reference.asset=AssetDatabase.GetAssetPath(value); }
                            visual.references.Add(reference);
                        }
                        n.visuals.Add(visual);
                    }
                    panel.nodes.Add(n);
                }
                foreach(var c in root.GetComponents<Component>()) if(c is MonoBehaviour && !VisualType(c))
                {
                    var p=new SerializedObject(c).GetIterator();
                    while(p.Next(true)) if(p.propertyType==SerializedPropertyType.ObjectReference && p.objectReferenceValue is Component component && indexes.TryGetValue(component.transform,out int index)) panel.roles.Add(new Role{name=p.propertyPath,node=index});
                    else if(p.propertyType==SerializedPropertyType.ObjectReference && p.objectReferenceValue is GameObject go && indexes.TryGetValue(go.transform,out int goIndex)) panel.roles.Add(new Role{name=p.propertyPath,node=goIndex});
                }
                document.panels.Add(panel);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }
        File.WriteAllText("source-ui-resolved.json",JsonUtility.ToJson(document,true));
        Debug.Log("SOURCE_UI_EXPORT_OK panels="+document.panels.Count);
    }
}
