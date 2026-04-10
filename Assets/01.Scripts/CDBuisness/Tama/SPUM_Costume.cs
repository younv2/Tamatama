using UnityEngine;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using CD.Core;
using System.Linq;

public class SPUM_Costume : MonoBehaviour
{
    [System.Serializable]
    public struct EyeParts
    {
        public SpriteRenderer L_B_Eye;
        public SpriteRenderer R_B_Eye;
        public SpriteRenderer L_F_Eye;
        public SpriteRenderer R_F_Eye;
    }

    [System.Serializable]
    public struct HeadParts
    {
        public SpriteRenderer Hair;
        public SpriteRenderer FaceHair;
        public SpriteRenderer Helmet;
        public SpriteRenderer Head;
    }

    [System.Serializable]
    public struct BodyParts
    {
        public SpriteRenderer Back;
        public SpriteRenderer Cloth;
        public SpriteRenderer BodyArmor;
        public SpriteRenderer L_Arm;
        public SpriteRenderer L_OverArm;
        public SpriteRenderer R_Arm;
        public SpriteRenderer R_OverArm;
        public SpriteRenderer L_Foot;
        public SpriteRenderer L_OverFoot;
        public SpriteRenderer R_Foot;
        public SpriteRenderer R_OverFoot;
        public SpriteRenderer Body;
    }

    public EyeParts EyePart;
    public HeadParts HeadPart;
    public BodyParts BodyPart;

    /// <summary>
    /// TamaData의 VisualDNA 정보를 바탕으로 전체 외형을 적용합니다.
    /// </summary>
    public async UniTask SetVisualDNA(Dictionary<VisualPartType, string> _dna)
    {
        List<UniTask> tasks = new List<UniTask>();

        foreach (var pair in _dna)
        {
            tasks.Add(ApplyPartAsync(pair.Key, pair.Value));
        }

        await UniTask.WhenAll(tasks);
    }

    public async UniTask ApplyPartAsync(VisualPartType _type, string _partId)
    {
        if (string.IsNullOrEmpty(_partId)) 
        {
            ResetPart(_type);
            return;
        }

        // [수정] ID 기반 자동 경로 생성 규칙 적용: Images/Character/Costume/{Category}/{Id}.png
        string address = $"Images/Character/Costume/{_type}/{_partId}.png";

        // 1. 스프라이트 리스트 로드 (SPUM은 시트 형태)
        var sprites = await ResourcesSystem.Instance.LoadSpritesAsync(address);
        if (sprites == null || sprites.Count == 0) 
        {
            CDLogger.LogWarning($"[SPUM_Costume] 리소스를 찾을 수 없습니다: {address}. 어드레서블 주소를 확인하세요.");
            return;
        }

        // 2. 부위별 할당 로직 (SPUM 구조 대응)
        switch (_type)
        {
            case VisualPartType.Cloth:
                AssignSprites(sprites, new[] { "Body", "Left", "Right" }, 
                    new[] { BodyPart.Cloth, BodyPart.L_OverArm, BodyPart.R_OverArm });
                break;

            case VisualPartType.Armor:
                AssignSprites(sprites, new[] { "Body", "Left", "Right" }, 
                    new[] { BodyPart.BodyArmor, BodyPart.L_OverArm, BodyPart.R_OverArm });
                break;

            case VisualPartType.Pants:
                AssignSprites(sprites, new[] { "Left", "Right" }, 
                    new[] { BodyPart.L_OverFoot, BodyPart.R_OverFoot });
                break;

            case VisualPartType.Eyes:
                if (sprites.Count == 1)
                {
                    EyePart.L_B_Eye.sprite = EyePart.R_B_Eye.sprite = sprites[0];
                    EyePart.L_F_Eye.sprite = EyePart.R_F_Eye.sprite = sprites[0];
                }
                else
                {
                    AssignSprites(sprites, new[] { "Back", "Back", "Front", "Front" },
                        new[] { EyePart.L_B_Eye, EyePart.R_B_Eye, EyePart.L_F_Eye, EyePart.R_F_Eye });
                }
                break;

            case VisualPartType.Hair:
                if (HeadPart.Hair != null) HeadPart.Hair.sprite = sprites[0];
                break;

            case VisualPartType.FaceHair:
                if (HeadPart.FaceHair != null) HeadPart.FaceHair.sprite = sprites[0];
                break;

            case VisualPartType.Helmet:
                if (HeadPart.Helmet != null) HeadPart.Helmet.sprite = sprites[0];
                break;

            case VisualPartType.Back:
                if (BodyPart.Back != null) BodyPart.Back.sprite = sprites[0];
                break;

            case VisualPartType.Body:
                // [수정] SPUM 바디 시트의 다양한 명명 규칙 대응 (Arm_L vs L_Arm 등)
                AssignSprites(sprites, new[] { "Head", "Body", "Arm_L", "Arm_R", "Foot_L", "Foot_R" },
                    new[] { HeadPart.Head, BodyPart.Body, BodyPart.L_Arm, BodyPart.R_Arm, BodyPart.L_Foot, BodyPart.R_Foot },
                    new[] { "Head", "Body", "L_Arm", "R_Arm", "L_Foot", "R_Foot" }); // 보조 이름 추가
                break;
        }
    }

    private void AssignSprites(IList<Sprite> _sprites, string[] _names, SpriteRenderer[] _renderers, string[] _altNames = null)
    {
        if (_renderers == null) return;

        for (int i = 0; i < _renderers.Length; i++)
        {
            if (_renderers[i] == null) continue;

            // 1. 이름으로 찾기 (기본 이름)
            var sp = _sprites.FirstOrDefault(s => s.name.IndexOf(_names[i], System.StringComparison.OrdinalIgnoreCase) >= 0);
            
            // 2. 보조 이름으로 찾기
            if (sp == null && _altNames != null && i < _altNames.Length)
            {
                sp = _sprites.FirstOrDefault(s => s.name.IndexOf(_altNames[i], System.StringComparison.OrdinalIgnoreCase) >= 0);
            }

            // 3. 이름으로 못 찾으면 인덱스로 할당 (최후의 수단)
            if (sp == null && i < _sprites.Count) 
            {
                sp = _sprites[i];
                CDLogger.Log($"[SPUM_Costume] 이름 매칭 실패하여 인덱스 {i}로 할당: {sp.name} -> {_renderers[i].name}", CDLogType.System);
            }

            if (sp != null)
            {
                _renderers[i].sprite = sp;
            }
            else
            {
                CDLogger.LogWarning($"[SPUM_Costume] '{_names[i]}'에 해당하는 스프라이트를 찾을 수 없습니다.");
            }
        }
    }

    private void ResetPart(VisualPartType _type)
    {
        switch (_type)
        {
            case VisualPartType.Cloth:
                BodyPart.Cloth.sprite = null;
                BodyPart.L_Arm.sprite = null;
                BodyPart.R_Arm.sprite = null;
                break;
            case VisualPartType.Armor:
                BodyPart.BodyArmor.sprite = null;
                BodyPart.L_Arm.sprite = null;
                BodyPart.R_Arm.sprite = null;
                break;
            case VisualPartType.Pants:
                BodyPart.L_Foot.sprite = null;
                BodyPart.R_Foot.sprite = null;
                break;
            // ... 나머지 리셋 로직
        }
    }
}
