using UnityEngine;

public class HealPlayer : MonoBehaviour
{
    [SerializeField] private int _healValue;
    [SerializeField] private SOEvent _healSO;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (collision.TryGetComponent(out IDamagable health))
            {
                _healSO.CallEvent(transform.position, 1, 1);
                health.Heal(_healValue);
                gameObject.SetActive(false);
            }
        }
    }
}
