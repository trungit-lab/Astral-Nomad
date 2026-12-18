using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ArrowFindNearest : MonoBehaviour
{
    [SerializeField] private GameObject arrowPrefab, Player;
    [SerializeField] private Sprite arrowImage;
    [SerializeField] private float thresholdDistance = 10f;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private float R = 15;
    [SerializeField] private float borderSize = 100;
    [SerializeField] private float moveSpeed = 5f;
    [HideInInspector] public Animator animator;

    public List<QuestPointer> questPointers = new List<QuestPointer>();
    private Vector3 targetPosScreenPoint, playerScreenPos, direction, pointerScreenPos;

    private void Start()
    {
        ResolveReferences();
    }

    // The player is instantiated at runtime by GameManager.Awake, so it cannot be
    // assigned in the scene; resolve it (and the camera, if unset) from the runtime objects.
    private bool ResolveReferences()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        if (Player == null && GameManager.instance != null && GameManager.instance.Player != null)
            Player = GameManager.instance.Player.gameObject;

        return mainCamera != null && Player != null;
    }

    private void Update()
    {
        if (questPointers.Count == 0 || !ResolveReferences())
            return;

        playerScreenPos = mainCamera.WorldToScreenPoint(Player.transform.position);

        for (int i = questPointers.Count - 1; i >= 0; i--)
        {
            var arrow = questPointers[i];
            if (arrow.TargetGameObject == null)
            {
                Destroy(arrow.PointerGameObject);
                questPointers.RemoveAt(i);
                continue;
            }

            targetPosScreenPoint = mainCamera.WorldToScreenPoint(arrow.TargetGameObject.transform.position);

            bool isOffScreen = targetPosScreenPoint.x <= borderSize || targetPosScreenPoint.x >= Screen.width - borderSize
                            || targetPosScreenPoint.y <= borderSize || targetPosScreenPoint.y >= Screen.height - borderSize;

            float distanceToTarget = Vector3.Distance(transform.position, targetPosScreenPoint);
            if (distanceToTarget <= thresholdDistance)
            {
                arrow.PointerGameObject.SetActive(false);
                continue;
            }
            else
            {
                arrow.PointerGameObject.SetActive(true);
            }

            arrow.TargetPos = arrow.TargetGameObject.transform.position;
            direction = (targetPosScreenPoint - playerScreenPos).normalized;

            if (isOffScreen)
            {
                arrow.PointerImage.sprite = arrowImage;
                pointerScreenPos = targetPosScreenPoint;
                pointerScreenPos.x = Mathf.Clamp(pointerScreenPos.x, borderSize, Screen.width - borderSize);
                pointerScreenPos.y = Mathf.Clamp(pointerScreenPos.y, borderSize, Screen.height - borderSize);
            }
            else
            {
                pointerScreenPos = targetPosScreenPoint - direction * R;
                pointerScreenPos.x = Mathf.Clamp(pointerScreenPos.x, borderSize, Screen.width - borderSize);
                pointerScreenPos.y = Mathf.Clamp(pointerScreenPos.y, borderSize, Screen.height - borderSize);
            }

            arrow.PointerRectTransform.position = Vector3.Lerp(arrow.PointerRectTransform.position, pointerScreenPos, Time.deltaTime * moveSpeed);
            RotatePointerTowardTargetPos(arrow.PointerRectTransform, arrow.TargetPos);
        }
    }


    private void RotatePointerTowardTargetPos(RectTransform pointerRectTransform, Vector3 targetPos)
    {
        Vector3 toPos = targetPos;
        Vector3 fromPos = Player.transform.position;
        fromPos.z = 0;
        Vector3 dir = (toPos - fromPos).normalized;
        float angle = (Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg) % 360;
        pointerRectTransform.localEulerAngles = new Vector3(0, 0, angle);
    }

    public QuestPointer CreatePoint(GameObject target, Color color)
    {
        GameObject pointerObject = Instantiate(arrowPrefab, transform, false);
        QuestPointer questPointer = new QuestPointer(target, pointerObject.GetComponent<RectTransform>(), pointerObject.GetComponent<Image>(), arrowImage);
        questPointer.PointerImage.color = color;

        if (color == Color.red)
            questPointer.PointerGameObject.GetComponent<Animator>().enabled = true;
        else
            questPointer.PointerGameObject.GetComponent<Animator>().enabled = false;

        questPointers.Add(questPointer);
        return questPointer;
    }

    public void RemovePoint(GameObject target)
    {
        for (int i = questPointers.Count - 1; i >= 0; i--)
        {
            if (questPointers[i].TargetGameObject == target)
            {
                Destroy(questPointers[i].PointerGameObject);
                questPointers.RemoveAt(i);
                return;
            }
        }
    }

    public class QuestPointer
    {
        public GameObject TargetGameObject { get; private set; }
        public Vector3 TargetPos { get; set; }
        public RectTransform PointerRectTransform { get; private set; }
        public Image PointerImage { get; private set; }
        public GameObject PointerGameObject { get; private set; }

        public QuestPointer(GameObject targetGameObject, RectTransform pointerRectTransform, Image pointerImage, Sprite arrow)
        {
            TargetGameObject = targetGameObject;
            TargetPos = targetGameObject.transform.position;
            PointerRectTransform = pointerRectTransform;
            PointerImage = pointerImage;
            PointerGameObject = pointerRectTransform.gameObject;
            PointerImage.sprite = arrow;
        }
    }
}
