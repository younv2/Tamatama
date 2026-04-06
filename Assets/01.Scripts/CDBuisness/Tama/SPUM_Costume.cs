using UnityEngine;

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
    }

    [System.Serializable]
    public struct BodyParts
    {
        public SpriteRenderer Back;
        public SpriteRenderer Cloth;
        public SpriteRenderer BodyArmor;
        public SpriteRenderer L_Arm;
        public SpriteRenderer R_Arm;
        public SpriteRenderer L_Foot;
        public SpriteRenderer R_Foot;
    }

    public EyeParts EyePart;
    public HeadParts HeadPart;
    public BodyParts BodyPart;
}