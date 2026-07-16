using UnityEngine;
using UnityEngine.SceneManagement;

namespace BuildingSystem
{
    public class PreviewSystem : MonoBehaviour
    {
        [SerializeField]
        private float previewYOffset = 0.06f;
        [SerializeField]
        private GameObject cellIndicator;
        private GameObject previewObject;
        [SerializeField]
        private Material previewMaterialPrefab;
        private Material previewMaterialInstance;
        private Renderer cellIndicatorRenderer;
        void Start()
        {
            previewMaterialInstance = new Material(previewMaterialPrefab);
            cellIndicator.SetActive(false);
            cellIndicatorRenderer = cellIndicator.GetComponentInChildren<Renderer>();
        }

        public void StartShowingPlacementPreview(GameObject prefab, Vector2Int size)
        {
            previewObject = Instantiate(prefab);
            SceneManager.MoveGameObjectToScene(previewObject, gameObject.scene);
            PreparePreavie(previewObject);
            PrepareCursor(size);
            cellIndicator.SetActive(true);
        }

        private void PrepareCursor(Vector2Int size)
        {
            if (size.x > 0 || size.y > 0)
            {
                cellIndicator.transform.localScale = new Vector3(size.x, 1, size.y);
                cellIndicator.GetComponentInChildren<Renderer>().material.mainTextureScale = size;
            }
        }

        private void PreparePreavie(GameObject previewObject)
        {
            Renderer[] renderers = previewObject.GetComponentsInChildren<Renderer>();
            foreach (Renderer renderer in renderers)
            {
                Material[] materials = renderer.materials;
                for (int i = 0; i < materials.Length; i++)
                {
                    materials[i] = previewMaterialInstance;
                }
                renderer.materials = materials;
            }
        }

        public void StopShowingPreview()
        {
            cellIndicator.SetActive(false);
            if (previewObject != null)
                Destroy(previewObject);
        }

        public void UpdatePosition(Vector3 position, bool validity)
        {
            if (previewObject != null)
            {
                MovePreview(position);
                ApplyFeedbackToPreview(validity);
            }

            MoveCursor(position);
            ApplyFeedbackToCursor(validity);
        }

        private void ApplyFeedbackToPreview(bool validity)
        {
            Color c = validity ? Color.white : Color.red;
            c.a = 0.5f;
            previewMaterialInstance.color = c;
        }
        private void ApplyFeedbackToCursor(bool validity)
        {
            Color c = validity ? Color.white : Color.red;
            c.a = 0.8f;
            cellIndicatorRenderer.material.color = c;
        }

        private void MoveCursor(Vector3 position)
        {
            cellIndicator.transform.position = position;
        }

        private void MovePreview(Vector3 position)
        {
            previewObject.transform.position = new Vector3(position.x, position.y + previewYOffset, position.z);
        }

        internal void StartShowingRemovePreview()
        {
            cellIndicator.SetActive(true);
            PrepareCursor(Vector2Int.one);
            ApplyFeedbackToCursor(false);
        }
    }
}