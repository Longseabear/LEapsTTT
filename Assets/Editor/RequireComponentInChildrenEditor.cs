using TTT.Attributes;
using UnityEditor;
using UnityEngine;

namespace TTT
{
    [CustomEditor(typeof(MonoBehaviour), true)]
    public class RequireComponentInChildrenEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            // 현재 스크립트에 적용된 속성 확인
            var targetObject = (MonoBehaviour)target;
            var attributes = targetObject.GetType().GetCustomAttributes(typeof(RequireComponentInChildrenAttribute), true);

            foreach (RequireComponentInChildrenAttribute attribute in attributes)
            {
                // 자식 포함 컴포넌트 확인
                var requiredComponent = targetObject.GetComponentInChildren(attribute.RequiredType);
                if (requiredComponent == null)
                {
                    EditorGUILayout.HelpBox(
                        $"Missing required component of type {attribute.RequiredType.Name} in children.",
                        MessageType.Error
                    );
                }
            }
        }
    }
}


