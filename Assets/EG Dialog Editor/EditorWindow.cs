using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace EG.DialogEditor
{
    public class DialogEditorWindow : EditorWindow
    {
        public static DialogEditorWindow Instance { get; private set; }
        private DialogEditorGraphView graphView;
        private DialogSave currentSave;


        [MenuItem("EngineerGaming/Dialogue Editor")]
        public static DialogEditorWindow Open()
        {
            var window = GetWindow<DialogEditorWindow>();
            window.titleContent = new GUIContent("Dialogue Editor");
            window.minSize = new Vector2(500, 300);

            Instance = window;
            return window;
        }

        private void OnEnable()
        {
            BuildGraphView();
            BuildToolbar();
        }

        private void OnDisable()
        {
            if (graphView != null)
            { rootVisualElement.Remove(graphView); }
        }

        private void BuildGraphView()
        {
            graphView = new DialogEditorGraphView { name = "Dialogue Graph" };
            graphView.style.flexGrow = 1;

            rootVisualElement.Add(graphView);
        }

        private void BuildToolbar()
        {
            var toolbar = new Toolbar();

            StyleSheet toolbarStyleSheet = AssetDatabase.LoadAssetAtPath<StyleSheet>("Assets/EG Dialog Editor/StyleSheets/ToolbarStyles.uss");
            toolbar.styleSheets.Add(toolbarStyleSheet);

            var label = new Label("EG Dialogue Editor");
            label.name = "ToolbarLabel";
            toolbar.Add(label);

            #region AddNodes

            Rect viewCenterRect = new Rect(graphView.GetViewCenter(), Vector2.zero);

            var addNodeButton = new Button(() => graphView.CreateNode(new DialogNode(viewCenterRect, null)))
            { text = "+ Dialog Node" };
            toolbar.Add(addNodeButton);

            //var addEventNodeButton = new Button(() => graphView.CreateNode(new PrototypeEventNode(graphView.GetViewCenter(), graphView)))
            //{ text = "+ Event Node" };
            //toolbar.Add(addEventNodeButton);

            #endregion

            var clearButton = new Button(() => graphView.ClearGraph()) { text = "Clear" };
            toolbar.Add(clearButton);

            #region Load

            var loadField = new ObjectField("Load: ") { objectType = typeof(DialogSave) };
            loadField.Q<Label>().style.minWidth = 50;
            loadField.style.minWidth = 180;

            loadField.RegisterValueChangedCallback(value =>
            {
                if (value.newValue is DialogSave saveAsset)
                {
                    Load(saveAsset);
                }
            });
            toolbar.Add(loadField);

            #endregion

            #region Save

            string saveName = "";
            var saveNameField = new TextField("SaveName: ") { value = saveName };
            saveNameField.Q<Label>().style.minWidth = 50;
            saveNameField.style.minWidth = 180;

            saveNameField.RegisterValueChangedCallback(value =>
            { saveName = value.newValue; });

            saveNameField.SetValueWithoutNotify(saveName);
            toolbar.Add(saveNameField);


            var save = new Button(() => Save(saveName)) { text = "Save" };
            toolbar.Add(save);

            #endregion

            rootVisualElement.Insert(0, toolbar);
        }

        #region Save/Load

        void Save(string saveName)
        {

        }

        void Load(DialogSave saveAsset)
        {

        }

        #endregion
    }
}
