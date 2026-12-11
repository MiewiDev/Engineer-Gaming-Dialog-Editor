using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;

namespace EG.DialogEditor
{
    [CreateAssetMenu(fileName = "DialogSave", menuName = "Engineer Gaming/DialogSave")]
    public class DialogSave : ScriptableObject
    {
        [SerializeReference] public List<NodeBaseWrapper> nodes = new List<NodeBaseWrapper>();
    
        public void Init(List<NodeBaseWrapper> nodesIn)
        {
            nodes = new List<NodeBaseWrapper>(nodesIn);
            EditorUtility.SetDirty(this);
            AssetDatabase.SaveAssets();
        }


        [OnOpenAsset()]
        public static bool OpenGraph(int instanceID)
        {
            UnityEngine.Object data = EditorUtility.EntityIdToObject(instanceID);

            if (data is DialogSave save)
            {
                var window = DialogEditorWindow.Open();
                window.Load(save);
                return true;
            }

            return false;
        }

    }
}
