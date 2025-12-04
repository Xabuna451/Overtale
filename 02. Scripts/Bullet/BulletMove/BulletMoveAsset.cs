using UnityEngine;

[CreateAssetMenu(fileName = "BulletMoveAsset", menuName = "Scriptable Objects/BulletMoveAsset")]
public abstract class BulletMoveAsset : ScriptableObject
{
    // 스폰될 때 한 번 호출해서 초기화할 때 쓰고
    public virtual void OnSpawn(Bullet bullet) { }

    // 매 프레임(또는 FixedUpdate)마다 호출
    public abstract void Tick(Bullet bullet, float deltaTime);
}
