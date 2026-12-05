using UnityEngine;

namespace Player
{
    public class PlayerAnimation : MonoBehaviour
    {
        [SerializeField] private WeaponHandler playerWeapon;
        [SerializeField] private Movement playerMovement;

        [SerializeField] private GameObject skin;
        public bool right = true;

        [SerializeField] private Animator animatorPlayer, animatorWeapon;
        [SerializeField] private string currectAnimWeapon;
        [SerializeField] private string currentAnimation = "run_up";

        [SerializeField] private RuntimeAnimatorController baseController;
        [SerializeField] private RuntimeAnimatorController upController;
        [SerializeField] private RuntimeAnimatorController downController;
        [SerializeField] private RuntimeAnimatorController leftController;
        [SerializeField] private RuntimeAnimatorController rightController;

        [SerializeField]
        private RuntimeAnimatorController glockController, deagleController,
            akController, m4Controller, avpController;

        private int indexWeapon;
        private bool _isShoot;

        private void Update()
        {
            Vector2 input = playerMovement.MoveInput;
            PlayMoveAnimation(input);
        }

        public void Shoot()
        {
            _isShoot = true;
            Invoke(nameof(stopShoot), 0.5f);
        }
        private void stopShoot()
        {
            _isShoot = false;
        }

        public void PlayMoveAnimation(Vector2 dir)
        {
            string animWeapon = GetMovementAnimationName(dir, true);
            if (dir.x != 0)
            {
                bool shouldFaceRight = dir.x > 0;
                if (shouldFaceRight != right)
                {
                    FlipAll();
                }
            }
            if (currectAnimWeapon != "" && animatorWeapon.gameObject.activeInHierarchy)
                animatorWeapon.Play(animWeapon);

            string animName = "";

            if (playerMovement.isRolling)
            {
                animatorWeapon.gameObject.SetActive(false);
                if (dir.magnitude < 0.1f)
                {
                    // Извлекаем направление из последней анимации
                    string lastDirection = getVectorAnim(currentAnimation);
                    // Преобразуем строковое направление в вектор
                    animatorPlayer.runtimeAnimatorController = GetDirectionFromAnimationSuffix(lastDirection);

                    return;
                }

                float angle2 = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                if (angle2 < 0) angle2 += 360f;

                if (angle2 >= 315f || angle2 < 45f) animatorPlayer.runtimeAnimatorController = downController;
                else if (angle2 >= 45f && angle2 < 135f) animatorPlayer.runtimeAnimatorController = rightController;
                else if (angle2 >= 135f && angle2 < 225f) animatorPlayer.runtimeAnimatorController = upController;
                else if (angle2 >= 225f && angle2 < 315f) animatorPlayer.runtimeAnimatorController = leftController;

                return;
            }
            else
            {
                animatorWeapon.gameObject.SetActive(true);
                if (animatorPlayer.runtimeAnimatorController != baseController)
                {
                    animatorPlayer.runtimeAnimatorController = baseController;
                    // НЕ сбрасываем currentAnimation, а устанавливаем корректную анимацию движения
                    currentAnimation = GetMovementAnimationName(dir, true);
                    animatorPlayer.Play(currentAnimation);
                    return; // Выходим, чтобы не перезаписать анимацию
                }
            }

            if (_isShoot)
            {
                animName = getWeaponAnimName() + "shoot";
            }
            else if (dir.magnitude < 0.1f)
            {
                animName = getWeaponAnimName() + "idle";

                animName += getVectorAnim(currentAnimation);
                //print(animName);
                PlayAnimation(animName);
                return;
            }
            else
            {
                animName = getWeaponAnimName() + "run";
            }

            // Вычисляем угол направления в градусах
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            if (angle < 0) angle += 360f;

            // Определяем сектор (каждые 45°)
            if (angle >= 337.5f || angle < 22.5f) animName += "_right";
            else if (angle >= 22.5f && angle < 67.5f) animName += "_up-right";
            else if (angle >= 67.5f && angle < 112.5f) animName += "_up";
            else if (angle >= 112.5f && angle < 157.5f) animName += "_up-right";
            else if (angle >= 157.5f && angle < 202.5f) animName += "_right";
            else if (angle >= 202.5f && angle < 247.5f) animName += "_down-right";
            else if (angle >= 247.5f && angle < 292.5f) animName += "_down";
            else if (angle >= 292.5f && angle < 337.5f) animName += "_down-right";
            //print(animName);
            PlayAnimation(animName);
        }


        private void FlipAll()
        {
            right = !right;

            // Поворачиваем skin
            Vector3 skinScaler = skin.transform.localScale;
            skinScaler.x *= -1;
            skin.transform.localScale = skinScaler;

            // Поворачиваем оружие, если оно есть
            if (currectAnimWeapon != "")
            {
                Vector3 weaponScaler = animatorWeapon.gameObject.transform.localScale;
                weaponScaler.x *= -1;
                animatorWeapon.gameObject.transform.localScale = weaponScaler;
            }
        }
        private string getVectorAnim(string anim)
        {
            string[] parts = anim.Split('_');
            if (parts.Length > 1) return "_" + parts[parts.Length - 1];
            else return "error";
        }

        private void PlayAnimation(string newAnimation)
        {
            if (currentAnimation == newAnimation) return;
            animatorPlayer.Play(newAnimation);
            currentAnimation = newAnimation;
        }

        private string GetMovementAnimationName(Vector2 dir, bool forceUpdate)
        {
            string animName = dir.magnitude < 0.1f ? "idle" : "run";

            if (dir.magnitude >= 0.1f)
            {
                // Логика определения направления для бега
                float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                if (angle < 0) angle += 360f;

                if (angle >= 337.5f || angle < 22.5f) animName += "_right";
                else if (angle >= 22.5f && angle < 67.5f) animName += "_up-right";
                else if (angle >= 67.5f && angle < 112.5f) animName += "_up";
                else if (angle >= 112.5f && angle < 157.5f) animName += "_up-right";
                else if (angle >= 157.5f && angle < 202.5f) animName += "_right";
                else if (angle >= 202.5f && angle < 247.5f) animName += "_down-right";
                else if (angle >= 247.5f && angle < 292.5f) animName += "_down";
                else if (angle >= 292.5f && angle < 337.5f) animName += "_down-right";
            }
            else
            {
                // Для idle используем последнее известное направление
                animName += getVectorAnim(currentAnimation);
            }

            return animName;
        }
        private RuntimeAnimatorController GetDirectionFromAnimationSuffix(string directionSuffix)
        {
            switch (directionSuffix)
            {
                case "_up": return upController;
                case "_down": return downController;
                case "_left": return leftController;
                case "_right": return rightController;
                case "_up-right": return upController;   // или rightController в зависимости от приоритета
                case "_up-left": return upController;    // или leftController
                case "_down-right": return downController; // или rightController
                case "_down-left": return downController;  // или leftController
                default: return downController; // контроллер по умолчанию
            }
        }
        private string getWeaponAnimName()
        {
            string wName = playerWeapon.GetWeaponName();
            string result = "";
            if (wName == "Glock" || wName == "Deagle") result = "W1_";
            if (wName == "Ak47" || wName == "M4" || wName == "Avp" ||
                wName == "Vector" || wName == "SPAS12" || wName == "AWM" ||
                wName == "Minigun" || wName == "RPG") result = "W2_";
            //if (player.isAttack) result = "shoot_";
            return result;
        }
        public void SetWeaponController(int i)
        {
            indexWeapon = i;
            switch (i)
            {
                case 0:
                    animatorWeapon.runtimeAnimatorController = glockController;
                    currectAnimWeapon = "Pistol";
                    break;
                case 1:
                    animatorWeapon.runtimeAnimatorController = deagleController;
                    currectAnimWeapon = "Deagle";
                    break;
                case 2:
                    animatorWeapon.runtimeAnimatorController = akController;
                    currectAnimWeapon = "AK";
                    break;
                case 3:
                    animatorWeapon.runtimeAnimatorController = m4Controller;
                    currectAnimWeapon = "Mashinegun";
                    break;
                case 4:
                    animatorWeapon.runtimeAnimatorController = avpController;
                    currectAnimWeapon = "Sniper";
                    break;
                default:
                    currectAnimWeapon = "";
                    break;
            }
        }
    }
}