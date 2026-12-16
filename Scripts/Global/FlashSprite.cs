using Unity.VisualScripting;
using UnityEngine;

public class FlashSprite : MonoBehaviour
{
    [SerializeField] private float _flashTime;
    [SerializeField] private Material _flashMaterial;
    [SerializeField] private SpriteRenderer _sr;
    private Material _originalMaterial;

    void Awake()
    {   
        _originalMaterial = _sr.material;
    }

    public void Flash()
    {
        _sr.material = _flashMaterial;
        Invoke(nameof(ChangeBack), _flashTime);
    }

    private void ChangeBack()
    {
        _sr.material = _originalMaterial;
    }
}
