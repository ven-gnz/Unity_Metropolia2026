using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class TorchController : MonoBehaviour
{

    
    [SerializeField] private Light2D _torchLight;

    [SerializeField] private float normalIntensity = 2f;
    [SerializeField] private float swipeIntensity = 4f;
    private float intensityTransitionDuration = 0.5f;
    [SerializeField] private Animator _animator;

    [SerializeField] private Transform _torchPosition;

    [SerializeField] Swipe _swipe;

    [SerializeField] private float swipeCooldown = 1.5f;
    private bool _swipeForward = true;
    private float nextSwipeTime = 0.0f;
    private Swipe _activeSwipe;

    private Coroutine currentTransition;

    public Camera mainCamera;
    Vector2 _lookDirection;
    [SerializeField] private PlayerDirection _playerDirection;

    private float _horizontalOffset = 0.25f;
    private float _verticalOffset = 0.25f;

    [SerializeField] private float _positionLerpSpeed = 8f;

    private Vector2 _targetTorchPosition;

    private void Awake()
    {
        mainCamera = Camera.main;
        _playerDirection = FindAnyObjectByType<PlayerDirection>();
    }



    private void Update()
    {
        SetLookDirection(); // possibly leftover code from copying, should investigate
        // Query the quadrants here for applying the non swiping offsets
      

        if (Input.GetMouseButtonDown(1) && Time.time >= nextSwipeTime)
        {
                nextSwipeTime = Time.time + swipeCooldown;
                UseSwipe();   
        }
    
        _targetTorchPosition = GetRestingPosition();

        _torchPosition.localPosition = Vector2.Lerp(
            _torchPosition.localPosition,
            _targetTorchPosition,
            _positionLerpSpeed * Time.deltaTime
        );
    }

    private Vector2 GetRestingPosition()
    {
        switch (_playerDirection.CurrentQuadrant)
        {
            case DirectionQuadrant.North_East:
                return new Vector2(-_horizontalOffset, _verticalOffset);

            case DirectionQuadrant.North_West:
                return new Vector2(_horizontalOffset, _verticalOffset);

            case DirectionQuadrant.South_West:
                return new Vector2(_horizontalOffset, -_verticalOffset);

            case DirectionQuadrant.South_East:
                return new Vector2(-_horizontalOffset, -_verticalOffset);

            default:
                return Vector2.zero;
        }
    }



    public void StartSwipe()
    {
        if (currentTransition != null)
            StopCoroutine(currentTransition);

        currentTransition = StartCoroutine(
            ChangeIntensity(swipeIntensity)
        );
    }

    public void EndSwipe()
    {
        if (currentTransition != null)
            StopCoroutine(currentTransition);

        currentTransition = StartCoroutine(
            ChangeIntensity(normalIntensity)
        );
    }

    private IEnumerator ChangeIntensity(float targetIntensity)
    {
        float startIntensity = _torchLight.intensity;
        float elapsed = 0f;

        while (elapsed < intensityTransitionDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / intensityTransitionDuration
            );

            _torchLight.intensity = Mathf.Lerp(
                startIntensity,
                targetIntensity,
                t
            );

            yield return null;
        }

        _torchLight.intensity = targetIntensity;
        currentTransition = null;
    }



    void UseSwipe()
    {
        _animator.SetBool("isSwiping", true);
        AudioManager.Instance.PlayOnTorchSwiped();
        Swipe swipe = Instantiate(_swipe);
        StartSwipe();
        _activeSwipe = swipe;
        swipe.OnSwipeFinished += HandleSwipeFinished;
        swipe.Initialize(
        GameManager.Instance.GetPlayerReference().transform.position,
        _lookDirection,
        _swipeForward);
        _swipeForward = !_swipeForward;
    }

    void SetLookDirection()
    {
        Vector2 mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        _lookDirection = (mousePosition - (Vector2)transform.position).normalized;
    }

    private void HandleSwipeFinished()
    {
        
        if (_activeSwipe != null)
        {
            _activeSwipe.OnSwipeFinished -= HandleSwipeFinished;
        }

        _activeSwipe = null;
        EndSwipe();
        _animator.SetBool("isSwiping", false);
    }
}
