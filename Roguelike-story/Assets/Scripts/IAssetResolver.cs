using Cysharp.Threading.Tasks;
using UnityEngine;

public interface IAssetResolver
{
    // 실제 에셋은 Addressables 키나 GUID로 연결해 두고 데이터에는 “키 문자열”만 둠
    // 키 -> Sprite/Texture/AudioClip 등을 비동기로 로드
    UniTask<Sprite> LoadSpriteAsync(string key);
}