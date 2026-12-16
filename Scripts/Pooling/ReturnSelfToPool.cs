using UnityEngine;
using System.Collections;

public class ReturnSelfToPool : MonoBehaviour
{
    [SerializeField] bool _hasParticle;
    [SerializeField] bool _hasAudio;

    private ParticleSystem _ps;
    private AudioSource _audio;
    private ObjectPool _pool;

    void Awake() 
    {
        TryGetComponent(out _ps);
        TryGetComponent(out _audio);
    }

    public void OnEnable()
    {
        if (_hasParticle)
            StartCoroutine(WaitForParticleEnd());

        if (_hasAudio)
            StartCoroutine(WaitForAudioEnd());
    }

    private IEnumerator WaitForParticleEnd()
    {
        yield return new WaitWhile(() => _ps.IsAlive());
        
        _pool = transform.parent.GetComponent<ObjectPool>();
        _pool.ReturnObject(gameObject);
    }

    private IEnumerator WaitForAudioEnd()
    {
        yield return new WaitWhile(() => _audio.isPlaying);
        
        _pool = transform.parent.GetComponent<ObjectPool>();
        _pool.ReturnObject(gameObject);
    }
}
