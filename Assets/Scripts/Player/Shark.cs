using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading;
using WBTWeen;

public class Shark : MonoBehaviour
{
    [SerializeField] private SpriteRenderer[] mSharkImageArr = new SpriteRenderer[2];
    [SerializeField] private AnimationCurve mMoveCurve;
    [SerializeField] private BoxCollider2D mAttackBox;

    [SerializeField] private AudioSource mAudioSource;

    [SerializeField] private Transform mLineInkTrs;

    private float mExplosionSize;
    private float mExplosionDamage;
    public void Init(Vector3 worldPos, float angle, bool bFlip, float moveDamage, float explosionDamage, float explosionSize, float lineSize)
    {
        // world pos에서 dir반대 방향으로 일정수치 만큼 뒤에 생성 된다.
        // 방향에 맞춰 오브젝트 회전
        // 회전 방향에 맞춰 이미지 플립
        // 총과 같은 회전 및 방향을 가질테니 그대로 입력 받기

        mAudioSource.clip = AudioManager.Instance.GetSFX(ESFXClip.SharkMove);
        mAudioSource.Play();

        foreach (var sr in mSharkImageArr)
        {
            sr.flipY = bFlip;
        }
        transform.eulerAngles = new Vector3(0, 0, angle);
        transform.position = worldPos + transform.right * 3f;

        mLineInkTrs.localScale = new Vector3(1.8f, lineSize, 1);

        mExplosionSize = explosionSize;
        mExplosionDamage = explosionDamage;
        mAttackBox.transform.localScale = new Vector3(1f, 1f, moveDamage);
        transform.Move(worldPos - transform.right * 3f, 1f).OnComplete(MoveEndCallback).SetEase(mMoveCurve);
    }


    private void MoveEndCallback()
    {
        mAudioSource.Stop();

        // Explosion 생성
        GameManager.Instance.CreateExplosion(transform.position, mExplosionSize, mExplosionDamage);

        // 객체 돌려 보내기
        GameObjectPool.ReturnObject(gameObject);
    }
}
