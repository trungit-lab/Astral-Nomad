using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace Solar
{
    public class SkillRoller : MonoBehaviour
    {
        [SerializeField] private RectTransform skillContainer;
        [SerializeField] private Image skillImagePrefab;
        [SerializeField] private float rollDuration = 2f;
        [SerializeField] private float scrollSpeed = 1000f;
        [SerializeField] private float skillHeight = 100f;
        [SerializeField] private int visibleSkills = 3;

        private List<Sprite> _skillSprites = new List<Sprite>();
        private List<Image> _skillImages = new List<Image>();
        private bool _isRolling = false;
        private Sprite _predefinedResult;

        public float RollDuration => rollDuration;

        private int _currentIndex = 0; // Index của sprite đang ở giữa

        public void InitListSkill(List<Sprite> skillSprites)
        {
            _skillSprites.Clear();
            _skillSprites = skillSprites.ToList();
            InitializeSkillImages();
        }

        public void RollSkill(Sprite predefinedResult, Action callback)
        {
            if (_skillSprites == null || _skillSprites.Count == 0)
            {
                Debug.LogWarning("Skill list is empty or not initialized!");
                return;
            }

            if (!_skillSprites.Contains(predefinedResult))
            {
                Debug.LogWarning("Predefined result is not in the skill list!");
                return;
            }

            if (!_isRolling)
            {
                gameObject.SetActive(true);
                StartCoroutine(RollSkillCoroutine(predefinedResult ,callback));
            }
        }

        private void InitializeSkillImages()
        {
            // Xóa cũ
            foreach (var img in _skillImages)
                Destroy(img.gameObject);
            _skillImages.Clear();

            // Tạo item mới (tự layout, không dùng LayoutGroup)
            for (int i = 0; i < _skillSprites.Count + visibleSkills; i++)
            {
                Image newImage = Instantiate(skillImagePrefab, skillContainer);
                newImage.gameObject.SetActive(true);

                // Tự set vị trí
                newImage.rectTransform.anchoredPosition = new Vector2(0, -i * skillHeight);

                // Gán sprite ban đầu
                newImage.sprite = _skillSprites[i % _skillSprites.Count];
                newImage.name = $"Skill_{i}";
                _skillImages.Add(newImage);
            }
        }

        private IEnumerator RollSkillCoroutine(Sprite predefinedResult, Action callback)
        {
            _isRolling = true;
            float elapsed = 0f;

            // Ngay từ đầu: ép Skill_0 thành predefinedResult
            Image fixedImage = _skillImages.FirstOrDefault(img => img.name == "Skill_0");
            if (fixedImage != null)
            {
                fixedImage.sprite = predefinedResult;
            }
            else
            {
                Debug.LogError("Không tìm thấy Skill_0!");
            }

            // --- 1. Roll tự do ---
            while (elapsed < rollDuration)
            {
                float move = scrollSpeed * Time.unscaledDeltaTime;

                foreach (var img in _skillImages)
                    img.rectTransform.anchoredPosition -= new Vector2(0, move);

                // recycle
                for (int i = 0; i < _skillImages.Count; i++)
                {
                    if (_skillImages[i].rectTransform.anchoredPosition.y < -(visibleSkills + 1) * skillHeight)
                    {
                        float topY = _skillImages.Max(im => im.rectTransform.anchoredPosition.y);
                        _skillImages[i].rectTransform.anchoredPosition = new Vector2(0, topY + skillHeight);

                        // Giữ nguyên Skill_0 = predefinedResult, còn lại random như thường
                        if (_skillImages[i].name != "Skill_0")
                        {
                            int randomIndex = UnityEngine.Random.Range(0, _skillSprites.Count);
                            _skillImages[i].sprite = _skillSprites[randomIndex];
                        }
                        else
                        {
                            _skillImages[i].sprite = predefinedResult;
                        }
                    }
                }

                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            // --- 2. Snap Skill_0 vào giữa ---
            // Snap Skill_0 vào giữa
            if (fixedImage != null)
            {
                // vị trí giữa thật sự
                float middleY = -((visibleSkills - 1) / 2f) * skillHeight;
                // offset từ Skill_0 tới giữa
                float offset = fixedImage.rectTransform.anchoredPosition.y - middleY;

                // cộng thêm 1 step để "đẩy lên"
                offset -= skillHeight;

                // dịch toàn bộ list
                foreach (var img in _skillImages)
                {
                    var pos = img.rectTransform.anchoredPosition;
                    img.rectTransform.anchoredPosition = new Vector2(pos.x, pos.y - offset);
                }
            }


            Debug.Log($"Final displayed skill: {predefinedResult.name}");
            _isRolling = false;
            callback?.Invoke();
        }

    }
}
