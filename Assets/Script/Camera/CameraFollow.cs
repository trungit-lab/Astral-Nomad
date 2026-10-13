using DG.Tweening;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    private Player player => GameManager.instance.Player;
    [SerializeField] Vector3 offset;
    [SerializeField] float smoothSpeed = 0.125f;
    private Vector3 targetPosition;
    [SerializeField] private Camera m_Camera;
    [SerializeField] private float IntScale = 0.2f;
    private float StartSize;
    float currentSize;
    float velocityStartPlayer;
    float maxSpeedPlayer;
    float camerasizeBlackHole;
    
    private Transform _cameraTransform;

    private void Start()
    {
        StartSize = m_Camera.orthographicSize;
        currentSize = StartSize + (int)player.characterType * IntScale;
        velocityStartPlayer = player.velocityStart;
        maxSpeedPlayer = player.maxSpeed;
        if (m_Camera != null)
        {
            m_Camera.orthographicSize = currentSize;
        }
        GameManager.instance.status.coefficientGravitational = 1 * ((StartSize + (int)player.characterType * IntScale) / StartSize);
        
        _cameraTransform = m_Camera.transform;

    }

    public void SetPosition()
    {
        _cameraTransform.position = player.tf.position + offset;
    }

    void FixedUpdate()
    {
        
        if(player.isDead || player == null)
            return;
        
        if (player.canControl)
        {
            Vector3 desiredPosition = player.tf.position + offset;
            targetPosition = desiredPosition;
        }

        Vector3 smoothedPosition = Vector3.Lerp(_cameraTransform.position, targetPosition, smoothSpeed);
        _cameraTransform.position = smoothedPosition;

        if (player.characterType != CharacterType.BlackHole)
        {
            camerasizeBlackHole = 0;
        }
        else
        {
            camerasizeBlackHole = (player.rb.mass - 100000) * 0.00012f;
        }
        OnChangeSize(StartSize + (int)player.characterType * IntScale + camerasizeBlackHole);
    }

    public void OnChangeSize(float newSize)
    {
        if (currentSize != newSize)
        {
            if (m_Camera != null)
            {
                DOTween.To(() => m_Camera.orthographicSize, x => m_Camera.orthographicSize = x, newSize, 1f)
                    .OnComplete(() =>
                    {
                        //SpawnPlanets.instance.UpdateDistanceSpawn();
                        //SpawnPlanets.instance.UpdateRespawnPointList();
                    });
                // player.velocityStart = velocityStartPlayer * ((StartSize + (int)player.characterType * IntScale) / StartSize);
                // player.maxSpeed = maxSpeedPlayer * ((StartSize + (int)player.characterType * IntScale) / StartSize);
                player.UpdateMoveSpeed();
                GameManager.instance.status.coefficientGravitational = 1 * ((StartSize + (int)player.characterType * IntScale / 2) / StartSize);
            }
            currentSize = newSize;
        }

    }
}
