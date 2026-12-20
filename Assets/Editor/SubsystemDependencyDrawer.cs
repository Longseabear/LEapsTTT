using TTT.System.SubSystems;
using UnityEditor;
using UnityEngine;

namespace TTT.Assets.Editor
{

    [CustomPropertyDrawer(typeof(SubsystemDependencyAttribute))]
    public class SubsystemDependencyDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            // 속성 정보를 가져옴
            SubsystemDependencyAttribute requireParent = (SubsystemDependencyAttribute)attribute;
            Component targetComponent = ((MonoBehaviour)property.serializedObject.targetObject).GetComponentInParent(requireParent.RequiredType);

            if (targetComponent == null)
            {
                EditorGUI.HelpBox(position, $"{requireParent.RequiredType.Name} 컴포넌트가 부모 오브젝트에 필요합니다.", MessageType.Warning);
            }
            else
            {
                EditorGUI.PropertyField(position, property, label, true);
            }
        }
    }

}