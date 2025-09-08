using UnityEngine;
using WBTWeen;

public class Egg : MonoBehaviour
{
    [SerializeField] private Collider2D mCollider;

    private void Start()
    {
        ObserverCenter.Instance.AddObserver(ReturnByMessage, GameManager.WAVE_END_KEY);
    }

    public void Init(Vector3 from, Vector3 to)
    {
        AudioManager.Instance.PlayOneShotSFX(ESFXClip.EggDrop,transform);
        mCollider.enabled = false;
        transform.position = from;
        transform.Move(to, 0.3f).OnComplete(MoveEnd).Play();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        AudioManager.Instance.PlayOneShotSFX(ESFXClip.EggPickup, transform);
        mCollider.enabled = false;
        PlayRecordManager.Instance.EggCount += 1;
        transform.Move(transform.position + Vector3.up*0.1f, 0.2f).OnComplete(Return);
    }
    private void MoveEnd()
    {
        mCollider.enabled = true;
    }
    private void Return()
    {
        GameObjectPool.ReturnObject(gameObject);
    }
    private void ReturnByMessage(Notification noti)
    {
        Return();
    }
}
