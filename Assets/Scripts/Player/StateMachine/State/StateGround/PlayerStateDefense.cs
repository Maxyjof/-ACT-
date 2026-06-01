using UnityEngine;

namespace Game.Player
{
    public class PlayerStateDefense : PlayerStateGround
    {
        private Vector2 _oringinalPosition;
        private float _oringinalAngle;

        public override void OnEnter()
        {
            base.OnEnter();

            _oringinalPosition = Parameters.AniController.WeaponSpriteRenderer.transform.localPosition;
            _oringinalAngle = Parameters.AniController.WeaponSpriteRenderer.transform.localEulerAngles.z;

            AniController.PlayDefense();
        }

        public override void OnExit()
        {
            base.OnExit();
            
            Parameters.AniController.WeaponSpriteRenderer.transform.localPosition = _oringinalPosition;
            Parameters.AniController.WeaponSpriteRenderer.transform.localRotation = Quaternion.Euler(0f, 0f, _oringinalAngle);
        }
    }
}