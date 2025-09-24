#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;
using WholeMart.InGame.Prop;

namespace WholeMart.InGame
{
    [CustomEditor(typeof(PropBase), true), CanEditMultipleObjects]
    public class PropBaseEditor : Editor
    {
        private static void ApplyAutoAttach(PropBase comp)
        {
            if (comp == null) return;

            var so = new SerializedObject(comp);
            var meshRendererProperty = so.FindProperty("propRenderer");
            var rigidProperty = so.FindProperty("propRigidbody");
            var meshColliderProperty = so.FindProperty("propCollider");
            var propTypeProperty = so.FindProperty("propType");
            var scaleTransformProperty = so.FindProperty("scaleTransform");
            var hintPivotProperty = so.FindProperty("hintScaleTransform");

            var renderers = comp.GetComponentsInChildren<Renderer>(true);
            Renderer propRenderer = null;
            for (var i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] is ParticleSystemRenderer)
                    continue;

                propRenderer = renderers[i];
                meshRendererProperty.objectReferenceValue = propRenderer;
                break;
            }

            rigidProperty.objectReferenceValue = comp.GetComponentInChildren<Rigidbody>(true);
            var collider = comp.GetComponentInChildren<Collider>(true);
            if (collider is MeshCollider mc && mc.sharedMesh == null)
            {
                var meshFilter = comp.GetComponentInChildren<MeshFilter>(true);
                if (meshFilter != null && meshFilter.sharedMesh != null)
                {
                    mc.sharedMesh = meshFilter.sharedMesh;
                    mc.convex = true;
                    mc.isTrigger = false;
                    EditorUtility.SetDirty(mc);
                }
            }

            if (collider != null)
            {
                var colliderSO = new SerializedObject(collider);
                var matProp = colliderSO.FindProperty("m_Material");
                if (matProp.objectReferenceValue == null)
                {
                    var asset = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>("Assets/0.WM_Project/Data/PropPhysicsMaterial.physicMaterial");
                    matProp.objectReferenceValue = asset;
                    colliderSO.ApplyModifiedProperties();
                }
            }
            meshColliderProperty.objectReferenceValue = collider;
            propTypeProperty.enumValueIndex = Enum.TryParse(comp.name, true, out PropType parsedType) ? (int)parsedType : propTypeProperty.enumValueIndex;

            // 존재할 때만 설정
            var movementProp = so.FindProperty("movement");
            if (movementProp != null)
            {
                var guid = AssetDatabase.AssetPathToGUID("Assets/0.WM_Project/Data/PropMovementConfig.asset");
                var guidProp = movementProp.FindPropertyRelative("m_AssetGUID");
                if (guidProp != null)
                {
                    guidProp.stringValue = guid;
                }
            }
            var movementInSlotProp = so.FindProperty("movementInSlot");
            if (movementInSlotProp != null)
            {
                var guid = AssetDatabase.AssetPathToGUID("Assets/0.WM_Project/Data/PropMovementInSlotConfig.asset");
                var guidProp = movementInSlotProp.FindPropertyRelative("m_AssetGUID");
                if (guidProp != null)
                {
                    guidProp.stringValue = guid;
                }
            }

            // scaleTransform 세팅 및 계층 정리: root - pivot - collider - hint pivot - model
            if (scaleTransformProperty != null)
            {
                Transform pivotTr = null;
                for (int i = 0; i < comp.transform.childCount; i++)
                {
                    var child = comp.transform.GetChild(i);
                    if (string.Equals(child.name, "Pivot", StringComparison.OrdinalIgnoreCase))
                    {
                        pivotTr = child;
                        break;
                    }
                }
                if (pivotTr == null)
                {
                    var pivotGo = new GameObject("Pivot");
                    pivotTr = pivotGo.transform;
                    pivotTr.SetParent(comp.transform, false);
                    pivotTr.localPosition = Vector3.zero;
                    pivotTr.localRotation = Quaternion.identity;
                    pivotTr.localScale = Vector3.one;
                }

                if (collider != null)
                {
                    var colTr = collider.transform;
                    if (colTr.parent != pivotTr)
                    {
                        colTr.SetParent(pivotTr, true); // keep world pose
                    }
                }

                scaleTransformProperty.objectReferenceValue = pivotTr;

                if (collider != null && meshRendererProperty.objectReferenceValue is Renderer mainRenderer)
                {
                    var colTr = collider.transform;
                    var pivotPosZ = mainRenderer.bounds.center.z;
                    pivotPosZ *= 1f / pivotTr.lossyScale.z;
                    var localPos = colTr.localPosition;
                    localPos.z = -pivotPosZ;
                    colTr.localPosition = localPos;
                    localPos = pivotTr.localPosition;
                    localPos.z = pivotPosZ;
                    pivotTr.localPosition = localPos;
                    EditorUtility.SetDirty(colTr);
                }
            }

            if (hintPivotProperty != null && collider != null)
            {
                Transform pivotTr = null;

                for (int i = 0; i < collider.transform.childCount; i++)
                {
                    var child = collider.transform.GetChild(i);
                    if (string.Equals(child.name, "HintPivot", StringComparison.OrdinalIgnoreCase))
                    {
                        pivotTr = child;
                        break;
                    }
                }

                if (pivotTr == null)
                {
                    var pivotGo = new GameObject("HintPivot");
                    pivotTr = pivotGo.transform;
                    pivotTr.SetParent(collider.transform, false);
                    pivotTr.localPosition = Vector3.zero;
                    pivotTr.localRotation = Quaternion.identity;
                    pivotTr.localScale = Vector3.one;
                }

                hintPivotProperty.objectReferenceValue = pivotTr;

                if (propRenderer != null)
                {
                    var rendererTr = propRenderer.transform;
                    if (rendererTr.parent != pivotTr)
                    {
                        rendererTr.SetParent(pivotTr, true); // keep world pose
                    }
                    var pivotPosZ = propRenderer.bounds.center.z;
                    pivotPosZ *= 1f / pivotTr.lossyScale.z;
                    var localPos = rendererTr.localPosition;
                    localPos.z = -pivotPosZ;
                    rendererTr.localPosition = localPos;
                    localPos = pivotTr.localPosition;
                    localPos.z = pivotPosZ;
                    pivotTr.localPosition = localPos;
                    EditorUtility.SetDirty(rendererTr);
                }
            }

            so.ApplyModifiedProperties();
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            serializedObject.ApplyModifiedProperties();

            GUILayout.Space(10);

            if (GUILayout.Button("Auto Attach!"))
            {
                foreach (var o in targets)
                {
                    var comp = o as PropBase;
                    if (comp == null) continue;

                    if (PrefabUtility.IsPartOfPrefabAsset(comp))
                    {
                        var path = PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(comp);
                        if (string.IsNullOrEmpty(path))
                            path = AssetDatabase.GetAssetPath(comp);
                        if (!string.IsNullOrEmpty(path))
                        {
                            var root = PrefabUtility.LoadPrefabContents(path);
                            if (root != null)
                            {
                                var props = root.GetComponentsInChildren<PropBase>(true);
                                foreach (var p in props)
                                {
                                    ApplyAutoAttach(p);
                                }
                                PrefabUtility.SaveAsPrefabAsset(root, path);
                                PrefabUtility.UnloadPrefabContents(root);
                            }
                        }
                    }
                    else
                    {
                        ApplyAutoAttach(comp);
                    }
                }
            }
        }
    }
}
#endif
