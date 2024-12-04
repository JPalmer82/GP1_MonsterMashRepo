using UnityEngine;
using DG;
using DG.Tweening;

public class Building : MonoBehaviour
{
    private MeshDestroy mMeshDestroy;

    [Range(20.0f, 100.0f)][SerializeField] private float mMaxHealth = 100;
    [SerializeField] private float mCurrentHealth;

    private void Awake()
    {
        mMeshDestroy = GetComponent<MeshDestroy>();

        mCurrentHealth = mMaxHealth;
    }

    public void HitBuilding(float damageTaken)
    {
        mCurrentHealth -= damageTaken;
        transform.DOShakePosition(1, 1, 10, 30);

        if (mCurrentHealth <= 0)
        {
            mMeshDestroy.DestroyMesh();
        }
    }
}
