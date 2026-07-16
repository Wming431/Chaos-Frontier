using UnityEngine;

namespace Effect
{
    public class Shadow : MonoBehaviour
    {
        [Header("保留时长")]
        [SerializeField] float stayTime;
        [Header("初始透明度")]
        [SerializeField] float alpha;
        [Header("透明度变化倍率")]
        [SerializeField] float alphaRate;

        private float _activeTime;
        private Color _color = Color.white;
        private MeshFilter _meshFilter;
        private MeshRenderer _meshRenderer;

        private void Awake()
        {
            _meshFilter = GetComponent<MeshFilter>();
            _meshRenderer = GetComponent<MeshRenderer>();
        }
        private void FixedUpdate()
        {
            _color.a *= alphaRate;
            SetColor();
            if (Time.time >= _activeTime + stayTime) Destroy(gameObject);
        }
        public void SetState(Mesh mesh)
        {
            _meshFilter.mesh = mesh;
            SetColor();
        }
        private void OnEnable()
        {
            _color.a = alpha;
            _activeTime = Time.time;
        }
        private void SetColor()
        {
            _meshRenderer.material.color = _color;
        }
    }

}
