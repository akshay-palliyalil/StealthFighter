#define NAVMESHCOMPONENTS_SHOW_NAVMESHDATA_REF

using System.Linq;
using UnityEditor.IMGUI.Controls;
using UnityEditorInternal;
using UnityEngine.AI;
using UnityEngine;
using UnityEditor;
using UnityEditor.AI;
using System.Reflection;

namespace NavMeshPlus.Components.Editors
{
    [CanEditMultipleObjects]
    [CustomEditor(typeof(NavMeshSurface))]
    class NavMeshSurfaceEditor : Editor
    {
        SerializedProperty m_AgentTypeID;
        SerializedProperty m_BuildHeightMesh;
        SerializedProperty m_Center;
        SerializedProperty m_CollectObjects;
        SerializedProperty m_DefaultArea;
        SerializedProperty m_LayerMask;
        SerializedProperty m_OverrideTileSize;
        SerializedProperty m_OverrideVoxelSize;
        SerializedProperty m_Size;
        SerializedProperty m_TileSize;
        SerializedProperty m_UseGeometry;
        SerializedProperty m_VoxelSize;
        SerializedProperty m_MinRegionArea;
        SerializedProperty m_HideEditorLogs;

#if NAVMESHCOMPONENTS_SHOW_NAVMESHDATA_REF
        SerializedProperty m_NavMeshData;
#endif

        class Styles
        {
            public readonly GUIContent m_LayerMask = new GUIContent("Include Layers");
            public readonly GUIContent m_MinRegionArea = new GUIContent("Minimum Region Area");
        }

        static Styles s_Styles;
        BoxBoundsHandle m_BoundsHandle = new BoxBoundsHandle();

        bool editingCollider => EditMode.editMode == EditMode.SceneViewEditMode.Collider && EditMode.IsOwner(this);

        void OnEnable()
        {
            m_AgentTypeID = serializedObject.FindProperty("m_AgentTypeID");
            m_BuildHeightMesh = serializedObject.FindProperty("m_BuildHeightMesh");
            m_Center = serializedObject.FindProperty("m_Center");
            m_CollectObjects = serializedObject.FindProperty("m_CollectObjects");
            m_DefaultArea = serializedObject.FindProperty("m_DefaultArea");
            m_LayerMask = serializedObject.FindProperty("m_LayerMask");
            m_OverrideTileSize = serializedObject.FindProperty("m_OverrideTileSize");
            m_OverrideVoxelSize = serializedObject.FindProperty("m_OverrideVoxelSize");
            m_Size = serializedObject.FindProperty("m_Size");
            m_TileSize = serializedObject.FindProperty("m_TileSize");
            m_UseGeometry = serializedObject.FindProperty("m_UseGeometry");
            m_VoxelSize = serializedObject.FindProperty("m_VoxelSize");
            m_MinRegionArea = serializedObject.FindProperty("m_MinRegionArea");
            m_HideEditorLogs = serializedObject.FindProperty("m_HideEditorLogs");

#if NAVMESHCOMPONENTS_SHOW_NAVMESHDATA_REF
            m_NavMeshData = serializedObject.FindProperty("m_NavMeshData");
#endif

#if !UNITY_2022_2_OR_NEWER
            NavMeshVisualizationSettings.showNavigation++;
#endif
        }

#if !UNITY_2022_2_OR_NEWER
        void OnDisable()
        {
            NavMeshVisualizationSettings.showNavigation--;
        }
#endif

        public override void OnInspectorGUI()
        {
            if (s_Styles == null) s_Styles = new Styles();

            serializedObject.Update();

            var bs = NavMesh.GetSettingsByID(m_AgentTypeID.intValue);

            if (bs.agentTypeID != -1)
            {
                const float diagramHeight = 80.0f;
                Rect agentDiagramRect = EditorGUILayout.GetControlRect(false, diagramHeight);
                NavMeshEditorHelpers.DrawAgentDiagram(agentDiagramRect, bs.agentRadius, bs.agentHeight, bs.agentClimb, bs.agentSlope);
            }

            EditorGUILayout.PropertyField(m_AgentTypeID);
            EditorGUILayout.PropertyField(m_CollectObjects);

            if ((CollectObjects)m_CollectObjects.enumValueIndex == CollectObjects.Volume)
            {
                EditorGUI.indentLevel++;
                EditMode.DoEditModeInspectorModeButton(EditMode.SceneViewEditMode.Collider, "Edit Volume",
                    EditorGUIUtility.IconContent("EditCollider"), GetBounds, this);
                EditorGUILayout.PropertyField(m_Size);
                EditorGUILayout.PropertyField(m_Center);
                EditorGUI.indentLevel--;
            }
            else if (editingCollider)
            {
                EditMode.QuitEditMode();
            }

            EditorGUILayout.PropertyField(m_LayerMask, s_Styles.m_LayerMask);
            EditorGUILayout.PropertyField(m_UseGeometry);
            EditorGUILayout.Space();

            m_OverrideVoxelSize.isExpanded = EditorGUILayout.Foldout(m_OverrideVoxelSize.isExpanded, "Advanced");
            if (m_OverrideVoxelSize.isExpanded)
            {
                EditorGUI.indentLevel++;
                EditorGUILayout.PropertyField(m_DefaultArea);
                EditorGUILayout.PropertyField(m_OverrideVoxelSize);
                using (new EditorGUI.DisabledScope(!m_OverrideVoxelSize.boolValue))
                {
                    EditorGUILayout.PropertyField(m_VoxelSize);
                }
                EditorGUILayout.PropertyField(m_OverrideTileSize);
                using (new EditorGUI.DisabledScope(!m_OverrideTileSize.boolValue))
                {
                    EditorGUILayout.PropertyField(m_TileSize);
                }
                EditorGUILayout.PropertyField(m_MinRegionArea, s_Styles.m_MinRegionArea);
                using (new EditorGUI.DisabledScope(true))
                {
                    EditorGUILayout.PropertyField(m_BuildHeightMesh);
                }
                EditorGUILayout.PropertyField(m_HideEditorLogs);
                EditorGUI.indentLevel--;
            }

            serializedObject.ApplyModifiedProperties();

#if NAVMESHCOMPONENTS_SHOW_NAVMESHDATA_REF
            if (m_NavMeshData != null)
            {
                var nmdRect = EditorGUILayout.GetControlRect(true, EditorGUIUtility.singleLineHeight);
                EditorGUI.BeginProperty(nmdRect, GUIContent.none, m_NavMeshData);
                var rectLabel = EditorGUI.PrefixLabel(nmdRect, GUIUtility.GetControlID(FocusType.Passive), new GUIContent(m_NavMeshData.displayName));
                EditorGUI.EndProperty();

                using (new EditorGUI.DisabledScope(true))
                {
                    EditorGUI.BeginProperty(nmdRect, GUIContent.none, m_NavMeshData);
                    EditorGUI.ObjectField(rectLabel, m_NavMeshData, GUIContent.none);
                    EditorGUI.EndProperty();
                }
            }
#endif

            GUILayout.Space(5);
            GUILayout.BeginHorizontal();
            GUILayout.Space(EditorGUIUtility.labelWidth);
            if (GUILayout.Button("Clear"))
            {
                NavMeshAssetManager.instance.ClearSurfaces(targets);
                SceneView.RepaintAll();
            }
            if (GUILayout.Button("Bake"))
            {
                NavMeshAssetManager.instance.StartBakingSurfaces(targets);
            }
            GUILayout.EndHorizontal();

            var bakeOperations = NavMeshAssetManager.instance.GetBakeOperations();
            for (int i = bakeOperations.Count - 1; i >= 0; --i)
            {
                var op = bakeOperations[i];
                if (op.surface == null || !targets.Contains(op.surface)) continue;

                if (op.bakeOperation != null)
                {
                    float p = op.bakeOperation.progress;
                    if (p < 1f)
                    {
                        GUILayout.BeginHorizontal();
                        if (GUILayout.Button("Cancel", EditorStyles.miniButton))
                        {
                            UnityEngine.AI.NavMeshBuilder.Cancel(op.bakeData);
                            bakeOperations.RemoveAt(i);
                        }

                        EditorGUI.ProgressBar(EditorGUILayout.GetControlRect(), p, $"Baking: {p * 100:F0}%");
                        GUILayout.EndHorizontal();
                        Repaint();
                    }
                }
            }
        }

        Bounds GetBounds()
        {
            var navSurface = (NavMeshSurface)target;
            return new Bounds(navSurface.transform.position, navSurface.size);
        }

#if UNITY_2022_2_OR_NEWER
        [DrawGizmo(GizmoType.InSelectionHierarchy | GizmoType.Active | GizmoType.Pickable)]
        static void RenderGizmoSelected(NavMeshSurface navSurface, GizmoType gizmoType)
        {
            if (navSurface.navMeshDataInstance.valid)
            {
                var method = navSurface.navMeshDataInstance.GetType().GetMethod("FlagAsInSelectionHierarchy", BindingFlags.NonPublic | BindingFlags.Instance);
                if (method != null)
                {
                    method.Invoke(navSurface.navMeshDataInstance, null);
                }
            }

            RenderBoxGizmo(navSurface, gizmoType, true);
        }
#else
        [DrawGizmo(GizmoType.Selected | GizmoType.Active | GizmoType.Pickable)]
        static void RenderBoxGizmoSelected(NavMeshSurface navSurface, GizmoType gizmoType)
        {
            RenderBoxGizmo(navSurface, gizmoType, true);
        }
#endif

        static void RenderBoxGizmo(NavMeshSurface navSurface, GizmoType gizmoType, bool selected)
        {
            Color color = selected ? Color.cyan : Color.gray;
            if (!navSurface.enabled)
                color.a *= 0.5f;

            var oldColor = Gizmos.color;
            var oldMatrix = Gizmos.matrix;
            Gizmos.matrix = Matrix4x4.TRS(navSurface.transform.position, navSurface.transform.rotation, Vector3.one);
            Gizmos.color = color;

            if (navSurface.collectObjects == CollectObjects.Volume)
            {
                Gizmos.DrawWireCube(navSurface.center, navSurface.size);
            }
            else if (navSurface.navMeshData != null)
            {
                var bounds = navSurface.navMeshData.sourceBounds;
                Gizmos.DrawWireCube(bounds.center, bounds.size);
            }

            Gizmos.matrix = oldMatrix;
            Gizmos.color = oldColor;
        }
    }
}
