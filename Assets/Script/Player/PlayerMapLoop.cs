using System;
using System.Collections;
using Skybull;
using UnityEngine;

public class PlayerMapLoop : MonoBehaviour
{
    // private LayerMask _playerMask;
    private Character _character;

    [SerializeField]
    private float _maxSquareSize = 73;

    private CameraFollow _cameraFollow;

    private Vector3 _targetPosition;

    private void Awake()
    {
        _character = GetComponent<Character>();
        // _playerMask = LayerMask.GetMask("BlockPlayer");
        _cameraFollow = FindObjectOfType<CameraFollow>();
    }

    void LateUpdate()
    {
        _targetPosition = _character.tf.position;

        var haveUpdate = _targetPosition.x > _maxSquareSize
                         || _targetPosition.y > _maxSquareSize
                         || _targetPosition.x < -_maxSquareSize
                         || _targetPosition.y < -_maxSquareSize;

        if (false == haveUpdate)
        {
            //EnableTrigger(true);
            return;
        }

        if (_targetPosition.x > _maxSquareSize)
            _targetPosition.x = -_maxSquareSize + 1; //+ _targetPosition.x;// - _maxSquareSize;
        else if (_targetPosition.x < -_maxSquareSize)
            _targetPosition.x = _maxSquareSize - 1f; // + _targetPosition.x;// + _maxSquareSize;

        if (_targetPosition.y > _maxSquareSize)
            _targetPosition.y = -_maxSquareSize + 1f; // + _targetPosition.y;// - _maxSquareSize;
        else if (_targetPosition.y < -_maxSquareSize)
            _targetPosition.y = _maxSquareSize - 1f;

        StartCoroutine(EnableTrigger());
    }

    private IEnumerator EnableTrigger()
    {
        SetEnable(false);
        
        var renderers = GetComponentsInChildren<SpriteRenderer>();
        foreach (var r in renderers)
            r.enabled = false;

        yield return null;

        _character.tf.position = _targetPosition;
        SetEnable(true);
        
        foreach (var r in renderers)
            r.enabled = true;
    }

    private void SetEnable(bool enable)
    {
        _character.circleCollider2D.enabled = enable;

        foreach (var satellite in _character.listSatellites)
        {
            //satellite.enabled = enable;
            satellite.circleCollider2D.enabled = enable;
        }

        if (enable)
        {
            _cameraFollow.SetPosition();

        }

        _cameraFollow.enabled = enable;
    }

}