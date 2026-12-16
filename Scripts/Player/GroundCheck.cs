using UnityEngine;

public class GroundCheck : MonoBehaviour
{
    [Header("Ground Check Settings")]
    [SerializeField] private float _checkHeight;
    [SerializeField] private float _checkWidth = 0.45f;
    public LayerMask _groundLayer;

    public bool isGrounded()
    {
        return Physics2D.OverlapBox(transform.position, new Vector2(_checkWidth, _checkHeight), 0, _groundLayer);
    }
}