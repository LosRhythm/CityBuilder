using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PreviewSystem : MonoBehaviour
{
    [SerializeField] float previewYOffset = 0.06f;
    [SerializeField] GameObject cellIndicator;
    GameObject previewObject;

    [SerializeField] Material previewMaterialPrefab;
    Material previewMaterialInstance;
    Renderer cellIndicatorRenderer;

    void Start()
    {
        previewMaterialInstance = new Material(previewMaterialPrefab);
        cellIndicator.SetActive(false);
        cellIndicatorRenderer = cellIndicator.GetComponentInChildren<Renderer>();
    }

    public void StartShowingPlacementPreview(GameObject prefab, Vector2Int objectSize, Quaternion rotation)
    {
        previewObject = Instantiate(prefab);
        previewObject.transform.rotation = rotation;
        PreparePreview(previewObject, rotation);
        PrepareCursor(objectSize);
        cellIndicator.SetActive(true);
    }

    private void PreparePreview(GameObject previewObject, Quaternion rotation)
    {
        previewObject.transform.rotation = rotation;
        Renderer renderer = previewObject.GetComponentInChildren<Renderer>();

            Material[] materials = renderer.materials;
            for(int i = 0; i < materials.Length; i++)
            {
                materials[i] = previewMaterialInstance;
            }
            renderer.materials = materials;
        
    }

    private void PrepareCursor(Vector2Int objectSize)
    {
        if(objectSize.x > 0 || objectSize.y > 0)
        {
            cellIndicator.transform.localScale = new Vector3(objectSize.x, 1 , objectSize.y);
        }
    }

    public void StopShowingPlacementPreview()
    {
        cellIndicator.SetActive(false);
        if(previewObject != null)
        {
            Destroy(previewObject);
        }
    }

    public void UpdatePreviewPosition(Vector3 position, Vector3 offset, bool validity)
    {
        if(previewObject != null)
        {
            MovePreview(position + offset);
            ApplyFeedbackToPreview(validity);
        }

        MoveCursor(position);
        ApplyFeedbackToCursor(validity);
    }

    public void UpdatePreviewRotation(Quaternion rotation)
    {
        if(previewObject != null)
        {
            previewObject.transform.rotation = rotation;
        }
    }

    private void MovePreview(Vector3 position)
    {
        previewObject.transform.position = new Vector3(position.x, previewYOffset + position.y, position.z);
    }

    private void MoveCursor(Vector3 position)
    {
        cellIndicator.transform.position = position;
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
        c.a = 0.5f;
        cellIndicatorRenderer.material.color = c;
    }

    public void StartShowingRemovePreview()
    {
        cellIndicator.SetActive(true);
        PrepareCursor(Vector2Int.one);
        ApplyFeedbackToCursor(false);
    }
}
