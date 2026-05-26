using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("==== INPUT SETTINGS ====")]
    [SerializeField] PlayerInput playerInput;


    [Header("==== MOVE SETTINGS ====")]
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float accelerationTime = 3f;
    [SerializeField] float decelerationTime = 3f;
    [SerializeField] float moveSmoothFactor = 0.1f;


    [Header("==== VIEW SETTINGS ====")]
    [SerializeField] float viewSpeed = 5f;
    [SerializeField] public float maxViewAngle = 90f;
    [SerializeField] public float minViewAngle = -30f;

    [Header("==== SCROLL SETTINGS ====")]
    [SerializeField] float scrollSpeed = 5f;
    [SerializeField] float scrollSmoothFactor = 0.1f;


    [Header("==== CAMERA SETTINGS ====")]
    Camera _camera;


    WaitForFixedUpdate waitForFixedUpdate;
    Coroutine viewCoroutine;
    Coroutine moveCoroutine;
    Coroutine scrollCoroutine;
    Vector3 moveDirection;
    Rigidbody rb;
    bool isMoving;
    bool isViewHolding;
    private float currentYRotation;
    private float currentXRotation;

    void Awake()
    {
        _camera = GetComponent<Camera>();
        waitForFixedUpdate = new WaitForFixedUpdate();
    }

    void Start()
    {
        playerInput.SwitchToGameplay();
        rb = GetComponent<Rigidbody>();

        currentYRotation = _camera.transform.eulerAngles.y;
        currentXRotation = _camera.transform.eulerAngles.x;
        isMoving = false;
        isViewHolding = false;
    }


    void OnEnable()
    {
        playerInput.onMove += OnMove;
        playerInput.onStopMove += OnStopMove;

        playerInput.onViewHold += OnViewHold;
        playerInput.onStopViewHold += OnStopViewHold;

        playerInput.onScroll += OnScroll;
        playerInput.onStopScroll += OnStopScroll;
    }

    void OnDisable()
    {
        playerInput.onMove -= OnMove;
        playerInput.onStopMove -= OnStopMove;

        playerInput.onViewHold -= OnViewHold;
        playerInput.onStopViewHold -= OnStopViewHold;

        playerInput.onScroll -= OnScroll;
        playerInput.onStopScroll -= OnStopScroll;
    }

    #region MOVE

    void OnMove(Vector3 moveInput)
    {
        isMoving = true;
        if (moveCoroutine != null)
        {
            StopCoroutine(moveCoroutine);
        }
        moveCoroutine = StartCoroutine(MoveCoroutine(moveSmoothFactor, accelerationTime, moveInput));
        StopCoroutine(nameof(MovePositionLimitCoroutine));

    }

    void OnStopMove()
    {
        isMoving = false;
        if (moveCoroutine != null)
        {
            StopCoroutine(moveCoroutine);
        }
        moveCoroutine = StartCoroutine(MoveCoroutine(moveSmoothFactor, decelerationTime, Vector3.zero));
        StopCoroutine(nameof(MovePositionLimitCoroutine));
    }


    IEnumerator MoveCoroutine(float smoothFactor, float time, Vector3 moveInput)
    {
        while (true)
        {
            var currentForward = _camera.transform.forward.normalized;
            var currentRight = _camera.transform.right.normalized;
            moveDirection = (currentForward * moveInput.z + currentRight * moveInput.x + Vector3.up * moveInput.y).normalized * moveSpeed;
            rb.velocity = Vector3.LerpUnclamped(rb.velocity, moveDirection, smoothFactor * 0.1f);

            StartCoroutine(nameof(MovePositionLimitCoroutine));

            yield return waitForFixedUpdate;
        }
    }

    IEnumerator MovePositionLimitCoroutine()
    {
        while (true)
        {
            _camera.transform.position = ViewportLimitation.Instance.MoveablePosition(_camera.transform.position);
            yield return waitForFixedUpdate;
        }
    }

    #endregion

    #region VIEW
    void OnViewHold()
    {
        isViewHolding = true;
        if (viewCoroutine != null)
        {
            StopCoroutine(viewCoroutine);
        }
        currentYRotation = _camera.transform.eulerAngles.y;
        currentXRotation = _camera.transform.eulerAngles.x;
        viewCoroutine = StartCoroutine(ViewHoldCoroutine(viewSpeed));
    }

    void OnStopViewHold()
    {
        isViewHolding = false;
        if (viewCoroutine != null)
        {
            StopCoroutine(viewCoroutine);
        }
        viewCoroutine = StartCoroutine(ViewHoldCoroutine(0));
    }

    IEnumerator ViewHoldCoroutine(float viewSpeed)
    {
        while (true)
        {
            float mouseXInput = Input.GetAxis("Mouse X");
            float mouseYInput = Input.GetAxis("Mouse Y");

            //累计鼠标输入
            currentYRotation += mouseXInput * viewSpeed;
            currentXRotation += mouseYInput * viewSpeed;
            LimitRotatX();
            Quaternion viewRotation = Quaternion.AngleAxis(currentYRotation, Vector3.up);
            _camera.transform.rotation = viewRotation * Quaternion.AngleAxis(currentXRotation, Vector3.right);

            yield return waitForFixedUpdate;
        }
    }

    void LimitRotatX()
    {
        currentXRotation = Mathf.Clamp(currentXRotation, minViewAngle, maxViewAngle);
    }


    #endregion

    #region SCROLL
    void OnScroll(float scrollInput)
    {
        if (scrollCoroutine != null)
        {
            StopCoroutine(scrollCoroutine);
        }
        scrollCoroutine = StartCoroutine(ScrollingCoroutine(scrollInput));
        StopCoroutine(nameof(MovePositionLimitCoroutine));
    }

    void OnStopScroll()
    {
        if (scrollCoroutine != null)
        {
            StopCoroutine(scrollCoroutine);
        }
        scrollCoroutine = StartCoroutine(ScrollingCoroutine(0));
        StopCoroutine(nameof(MovePositionLimitCoroutine));
    }

    IEnumerator ScrollingCoroutine(float scrollInput)
    {
        while (true)
        {
            scrollInput = Mathf.Clamp(scrollInput, -1, 1);
            var currentForwardValue = _camera.transform.localPosition + _camera.transform.forward * scrollInput * scrollSpeed;
            _camera.transform.localPosition = Vector3.Lerp(_camera.transform.localPosition, currentForwardValue, scrollSmoothFactor * 0.1f);

            //float lastCurrentCameraXRotation = _camera.transform.rotation.eulerAngles.x;
            // if (isMoving == false && isViewHolding == false)
            // {
                
            //     LimitRotatXWhenScrolling(_camera.transform.rotation.eulerAngles.x);
            //     Debug.Log($"currentCameraXRotation: {_camera.transform.rotation.eulerAngles.x}, lastCurrentCameraXRotation: {lastCurrentCameraXRotation}");

            // }

            StartCoroutine(nameof(MovePositionLimitCoroutine));

            yield return waitForFixedUpdate;
        }
    }

    void LimitRotatXWhenScrolling(float currentCameraXRotation)
    {
        float targetMaxViewAngle = ViewportLimitation.Instance.ChangeMaxViewAngleInLowHeight(_camera.transform.localPosition);
        if (targetMaxViewAngle != -1)
        {
            if (currentCameraXRotation > targetMaxViewAngle)
            {
                _camera.transform.rotation = Quaternion.Euler(new Vector3(targetMaxViewAngle, _camera.transform.rotation.eulerAngles.y, _camera.transform.rotation.eulerAngles.z));
            }

        }
    }

    #endregion

}
