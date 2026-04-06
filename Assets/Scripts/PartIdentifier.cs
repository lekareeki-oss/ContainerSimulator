using UnityEngine;

public class PartIdentifier : MonoBehaviour
{
    public string partName;           // название для чеклиста
    public MeshRenderer meshRenderer; // для изменения цвета

    private Material originalMaterial;
    private bool isDefective = false;

    void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        if (meshRenderer && meshRenderer.material)
        {
            originalMaterial = meshRenderer.material;
        }
        else
        {
            Debug.LogWarning($"[PartIdentifier] У {gameObject.name} нет MeshRenderer!");
        }
    }

    public void SetDefective(bool defective, Material defectMaterial)
    {
        isDefective = defective;
        if (!meshRenderer) return;

        if (defective && defectMaterial)
        {
            meshRenderer.material = defectMaterial;
            Debug.Log($"[PartIdentifier] {partName} помечен как ДЕФЕКТ и покрашен в красный");
        }
        else if (!defective && originalMaterial)
        {
            meshRenderer.material = originalMaterial;
        }
    }

    public bool IsDefective()
    {
        return isDefective;
    }

    public string GetPartName()
    {
        return partName;
    }
}