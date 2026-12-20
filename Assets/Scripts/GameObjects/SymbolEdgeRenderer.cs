using Sirenix.OdinInspector;
using System.Collections;
using TTT.Common;
using TTT.GameObjects;
using UnityEngine;
using UnityEngine.Rendering;

namespace TTT.Assets.Scripts.GameObjects
{
    public class SymbolEdgeRenderer : MetadataComponent
    {
        public Renderer _Renderer { get; private set; }

        public Material _EdgeMaterial;

        public float SymbolEdgeIntensity = 1.03f;

        private void Awake()
        {
            Initialize();
        }

        [Button("Test")]
        public void Initialize()
        {
            _Renderer = GetComponent<Renderer>();
            foreach (Material mat in _Renderer.materials)
            {
                Debug.Log($"{mat.name} {mat.shader.name}");
                //PrintMaterialProperties(mat);

                if (mat.shader.name == Constant.Shader.EDGE_SHADER_NAME) _EdgeMaterial = mat;
            }
        }

        [Button("Enable")]
        public void EnableEdge()
        {
            _EdgeMaterial.SetFloat("_Scale", SymbolEdgeIntensity);
        }

        [Button("Disable")]
        public void DisableEdge()
        {
            _EdgeMaterial.SetFloat("_Scale", 0f);
        }

        public void OnDisable()
        {
            DisableEdge();
        }

        private void PrintMaterialProperties(Material mat)
        {
            Shader shader = mat.shader;
            int propertyCount = shader.GetPropertyCount();

            for (int i = 0; i < propertyCount; i++)
            {
                // 프로퍼티 이름과 유형 출력
                string propertyName = shader.GetPropertyName(i);
                ShaderPropertyType propertyType = shader.GetPropertyType(i);

                Debug.Log($"  Property: {propertyName} ({propertyType})");

                // 값 출력
                switch (propertyType)
                {
                    case ShaderPropertyType.Color:
                        Debug.Log($"    Value: {mat.GetColor(propertyName)}");
                        break;
                    case ShaderPropertyType.Vector:
                        Debug.Log($"    Value: {mat.GetVector(propertyName)}");
                        break;
                    case ShaderPropertyType.Float:
                    case ShaderPropertyType.Range:
                        Debug.Log($"    Value: {mat.GetFloat(propertyName)}");
                        break;
                    case ShaderPropertyType.Texture:
                        Debug.Log($"    Value: {mat.GetTexture(propertyName)?.name ?? "None"}");
                        break;
                    default:
                        Debug.Log($"    Value: Unknown property type");
                        break;
                }
            }
        }

    }
}