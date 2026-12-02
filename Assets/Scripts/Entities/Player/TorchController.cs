using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class TorchController : MonoBehaviour
{

    
    [SerializeField] private Light2D _torchLight;

    [SerializeField] private float normalIntensity = 2f;
    [SerializeField] private float swipeIntensity = 0.3f;
    [SerializeField] private Animator _animator;

    [SerializeField] private Transform _torchPosition;

    [SerializeField] Swipe _swipe;

    [SerializeField] private float swipeCooldown = 1.5f;
    private bool _swipeForward = true;
    private float nextSwipeTime = 1.0f;
    private Swipe _activeSwipe;

    private Coroutine currentTransition;

    public Camera mainCamera;
    Vector2 _lookDirection;
    [SerializeField] private PlayerDirection _playerDirection;

    private float _horizontalOffset = 0.25f;
    private float _verticalOffset = 0.25f;



    private void Awake()
    {
        mainCamera = Camera.main;
        _playerDirection = FindAnyObjectByType<PlayerDirection>();
    }



    private void Update()
    {
        SetLookDirection(); // possibly leftover code from copying, should investigate
        // Query the quadrants here for applying the non swiping offsets
        if (_activeSwipe != null)
        {
            // Swipe is currently active.
            _torchPosition.position = _activeSwipe.SwipePosition;
            return;

        }

        if (Time.time >= swipeCooldown)
        {
            _animator.SetBool("isSwiping", false);
        }

        if (Input.GetMouseButtonDown(1))
        {
            if (Time.time >= nextSwipeTime)
            {

                nextSwipeTime = Time.time + swipeCooldown;
                UseSwipe();
            }

        }

        float x = 0f;
        float y = 0f;

        switch (_playerDirection.CurrentQuadrant)
        {
            case DirectionQuadrant.North_East:
                x = -_horizontalOffset;
                y = _verticalOffset;
                break;

            case DirectionQuadrant.North_West:
                x = _horizontalOffset;
                y = _verticalOffset;
                break;

            case DirectionQuadrant.South_West:
                x = _horizontalOffset;
                y = -_verticalOffset;
                break;

            case DirectionQuadrant.South_East:
                x = -_horizontalOffset;
                y = -_verticalOffset;
                break;
        }

        _torchPosition.localPosition = new Vector2(x, y);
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
        float duration = 0.15f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = elapsed / duration;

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
        swipe.Initialize(
        GameManager.Instance.GetPlayerReference().transform.position,
        _lookDirection,
        _swipeForward);

        _activeSwipe = swipe;
        _swipeForward = !_swipeForward;
    }

    void SetLookDirection()
    {
        Vector2 mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        _lookDirection = (mousePosition - (Vector2)transform.position).normalized;
    }
}
