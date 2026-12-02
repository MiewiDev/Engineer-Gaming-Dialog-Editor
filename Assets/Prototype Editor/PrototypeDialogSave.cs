using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;

[CreateAssetMenu(fileName = "PrototypeDialogSave", menuName = "Scriptable Objects/PrototypeDialogSave")]
public class PrototypeDialogSave : ScriptableObject
{
    [SerializeReference] public List<ProtNodeBaseWrapper> nodes = new List<ProtNodeBaseWrapper>();

    public void Init(List<ProtNodeBaseWrapper> nodesIn)
    {
        nodes = new List<ProtNodeBaseWrapper>(nodesIn);
        EditorUtility.SetDirty(this);
        AssetDatabase.SaveAssets();
    }

    [OnOpenAsset()]
    public static bool OpenGraph(int instanceID)
    {
        UnityEngine.Object data = EditorUtility.EntityIdToObject(instanceID);

        if (data is PrototypeDialogSave save)
        {
            var window = PrototypeEditorWindow.Open();
            window.Load(save);
            return true;
        }

        return false;
    }

}
[Serializable]
public class ProtConnection
{
    public int OutputIndex;
    public int TargetNodeIndex;
}

[Serializable]
public class ProtNodeBaseWrapper
{
    [SerializeField] private string guid;
    public string Guid => guid;

    public List<ProtConnection> Connections = new List<ProtConnection>();

    [SerializeField] private Rect nodePosition = new Rect();
    public Rect NodePosition => nodePosition;

    public ProtNodeBaseWrapper() { }

    public ProtNodeBaseWrapper(Rect position, string guid)
    { nodePosition = position; this.guid = guid; }
}

[Serializable]
public class ProtDialogNodeWrapper : ProtNodeBaseWrapper
{
    public ProtDialogNodeWrapper() { }
    public ProtDialogNodeWrapper(Rect position, string guid) : base(position, guid) { }
}

[Serializable]
public class ProtStartNodeWrapper : ProtNodeBaseWrapper
{
    public ProtStartNodeWrapper() { }
    public ProtStartNodeWrapper(Rect position, string guid) : base(position, guid) { }
}

[Serializable]
public class ProtDecisionNodeWrapper : ProtNodeBaseWrapper
{
    [SerializeField] private List<string> options = new List<string>();
    public List<string> Options => options;

    public ProtDecisionNodeWrapper() { }
    public ProtDecisionNodeWrapper(Rect position, string guid, List<string> optionsIn) : base(position, guid)
    { options = optionsIn; }
}

[Serializable]
public class ProtEventNodeWrapper : ProtNodeBaseWrapper
{
    public ProtEventNodeWrapper() { }
    public ProtEventNodeWrapper(Rect position, string guid) : base(position, guid) { }
}

[Serializable]
public class ProtCheckpointNodeWrapper : ProtNodeBaseWrapper
{
    public ProtCheckpointNodeWrapper() { }
    public ProtCheckpointNodeWrapper(Rect position, string guid) : base(position, guid) { }
}
