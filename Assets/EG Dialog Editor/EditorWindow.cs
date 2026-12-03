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

            Rect viewCenterRect = new Rect(graphView.GetViewCenter(), Vector2.zero);

            #region AddNodes

            // Create Node Dropdown
            List<string> nodeTypes = new List<string>() { "+ DialogNode", "+ Event Node", "+ Decision Node" };
            var nodeDropdown = new DropdownField() 
            { name = "NodeDropdown" };
            nodeDropdown.AddToClassList("NodeCreate");

            nodeDropdown.choices = nodeTypes;
            string choice = nodeTypes[0];

            nodeDropdown.RegisterValueChangedCallback(evt =>
            { choice = evt.newValue; });
            toolbar.Add(nodeDropdown);


            // Create Node Button
            var CreateNode = new Button()
            { text = "+ Create Node" };

            CreateNode.AddToClassList("NodeCreate");

            CreateNode.clicked += () =>
            {
                switch (choice)
                {
                    case "+ DialogNode":
                        graphView.CreateNode(new DialogNode(viewCenterRect, null));
                        break;
                    case "+ Event Node":
                        graphView.CreateNode(new EventNode(viewCenterRect,null));
                        break;
                    case "+ Decision Node":
                        graphView.CreateNode(new DecisionNode(viewCenterRect, null));
                        break;
                }
            };

            toolbar.Add(CreateNode);

            #endregion

            VisualElement SaveClearContainer = new VisualElement();
            SaveClearContainer.AddToClassList("SaveLoad");

            #region Load

            var loadField = new ObjectField("Load: ") { objectType = typeof(DialogSave) };
            loadField.Q<Label>().style.minWidth = 40;
            loadField.style.minWidth = 180;

            loadField.RegisterValueChangedCallback(value =>
            {
                if (value.newValue is DialogSave saveAsset)
                {
                    Load(saveAsset);
                }
            });
            SaveClearContainer.Add(loadField);

            #endregion

            #region Save

            // Create SaveName Field
            string saveName = "";
            var saveNameField = new TextField("SaveName: ") { value = saveName };
            saveNameField.Q<Label>().style.minWidth = 50;
            saveNameField.style.minWidth = 280;

            saveNameField.RegisterValueChangedCallback(value =>
            { saveName = value.newValue; });

            saveNameField.SetValueWithoutNotify(saveName);
            SaveClearContainer.Add(saveNameField);

            // Create Save Button
            var save = new Button(() => Save(saveName)) 
            { text = "Save", name = "SaveButton" };

            SaveClearContainer.Add(save);

            #endregion

            // create Clear Button
            var clearButton = new Button(() => graphView.ClearGraph())
            { text = "Clear" , name = "ClearButton" };

            SaveClearContainer.Add(clearButton);
            toolbar.Add(SaveClearContainer);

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
