using UnityEngine;
using System;
using System.Collections;

public class ThrowController : MonoBehaviour
{
    // ====================================
    // REFERENCES
    // ====================================

    [Header("References")]

    [SerializeField]
    private PlayerRunController runController;

    [SerializeField]
    private JavelinController javelinPrefab;

    [SerializeField]
    private Transform javelinHoldPoint;

    [SerializeField]
    private Collider landingFieldCollider;


    [Header("Preparation Timer")]
    [SerializeField]
    private PreparationTimer preparationTimer;



    // ====================================
    // THROW SETTINGS
    // ====================================

    [Header("Throw Settings")]

    [SerializeField]
    private float baseThrowVelocity = 18f;

    [SerializeField]
    private float runContribution = 0.9f;

    [SerializeField, Min(1f)]
    private float maximumFlightDuration = 8f;


    // ====================================
    // ANGLE SETTINGS
    // ====================================

    [Header("Throw Angle")]

    [SerializeField]
    private float throwAngle = 35f;

    [SerializeField]
    private float minimumAngle = 15f;

    [SerializeField]
    private float maximumAngle = 60f;

    [SerializeField]
    private float angleChangeSpeed = 40f;


    // ====================================
    // THROW LINE
    // ====================================

    [Header("Throw Line")]

    [SerializeField]
    private float throwLineZ = 0f;


    // ====================================
    // INTERNAL VARIABLES
    // ====================================

    private bool isPreparing = false;

    private bool hasThrown = false;

    private JavelinController activeJavelin;

    private string releaseQualityLabel;

    private Coroutine flightTimeoutRoutine;

    private bool resultReported;


    // ====================================
    // RESULT EVENT
    // ====================================

    public event Action<bool, float, string>
        OnThrowCompleted;

    // Camera events

    public event Action<Transform>
        OnJavelinLaunched;

    public event Action
        OnJavelinLanded;


    // ====================================
    // UPDATE
    // ====================================

    private void Update()
    {

        if (hasThrown)
        {
            return;
        }

        if (preparationTimer != null &&
            !preparationTimer.HasTimeRemaining)
        {
            isPreparing = false;
            return;
        }


        HandlePreparation();

        HandleAngle();

        HandleRelease();
    }


    // ====================================
    // PREPARE THROW
    // ====================================

    private void HandlePreparation()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            isPreparing = true;

            Debug.Log("Preparing throw...");
        }
    }


    // ====================================
    // CHANGE ANGLE
    // ====================================

    private void HandleAngle()
    {
        if (!isPreparing)
        {
            return;
        }

        if (Input.GetKey(KeyCode.W))
        {
            throwAngle +=
                angleChangeSpeed *
                Time.deltaTime;
        }

        if (Input.GetKey(KeyCode.S))
        {
            throwAngle -=
                angleChangeSpeed *
                Time.deltaTime;
        }

        throwAngle = Mathf.Clamp(
            throwAngle,
            minimumAngle,
            maximumAngle
        );
    }


    // ====================================
    // RELEASE INPUT
    // ====================================

    private void HandleRelease()
    {
        if (!isPreparing)
        {
            return;
        }

        if (Input.GetKeyUp(KeyCode.LeftShift))
        {
            ThrowJavelin();
        }
    }


    // ====================================
    // THROW JAVELIN
    // ====================================

    private void ThrowJavelin()
    {
        hasThrown = true;
        resultReported = false;

        if (preparationTimer != null)
            preparationTimer.StopTimer();

        isPreparing = false;

        runController.StopRunning();


        float distanceToLine =
            throwLineZ - transform.position.z;


        // FOUL CHECK

        if (distanceToLine < 0f)
        {
            Debug.Log("FOUL!");

            ReportThrowResult(false, 0f, "FOUL", false);

            return;
        }


        float releaseQuality =
            CalculateReleaseQuality(
                distanceToLine
            );


        releaseQualityLabel =
            GetReleaseQualityLabel(
                distanceToLine
            );


        float playerSpeed =
            runController.CurrentSpeed;


        float stability =
            CalculateStability(
                playerSpeed
            );


        float launchSpeed =
            (
                baseThrowVelocity +
                playerSpeed * runContribution
            )
            *
            releaseQuality
            *
            stability;


        float angleRadians =
            throwAngle * Mathf.Deg2Rad;


        float forwardVelocity =
            launchSpeed *
            Mathf.Cos(angleRadians);


        float upwardVelocity =
            launchSpeed *
            Mathf.Sin(angleRadians);


        Vector3 launchVelocity =
            new Vector3(
                0f,
                upwardVelocity,
                forwardVelocity
            );


        activeJavelin =
            Instantiate(
                javelinPrefab,
                javelinHoldPoint.position,
                Quaternion.Euler(
                    90f - throwAngle,
                    0f,
                    0f
                )
            );

        // Tell the camera to follow this javelin.

        OnJavelinLaunched?.Invoke(
            activeJavelin.transform
        );


        // Subscribe before launching so we
        // cannot miss the landing notification.

        activeJavelin.OnJavelinLanded +=
            HandleJavelinLanding;


        activeJavelin.Launch(
            launchVelocity,
            throwLineZ,
            landingFieldCollider
        );

        flightTimeoutRoutine = StartCoroutine(WaitForJavelinResolution());


        Debug.Log(
            "Release Quality: " +
            releaseQualityLabel
        );
    }


    // ====================================
    // HANDLE JAVELIN LANDING
    // ====================================

    private void HandleJavelinLanding(
    float distance
)
    {
        ReportThrowResult(true, distance, releaseQualityLabel, true);
    }

    private IEnumerator WaitForJavelinResolution()
    {
        yield return new WaitForSeconds(maximumFlightDuration);
        flightTimeoutRoutine = null;

        if (resultReported)
            yield break;

        Debug.LogWarning("Javelin did not land in the valid sector before the flight timeout.");
        ReportThrowResult(false, 0f, "NO MARK", true);
    }

    private void ReportThrowResult(bool isValid, float distance, string quality, bool returnCamera)
    {
        if (resultReported)
            return;

        resultReported = true;

        if (flightTimeoutRoutine != null)
        {
            StopCoroutine(flightTimeoutRoutine);
            flightTimeoutRoutine = null;
        }

        if (activeJavelin != null)
            activeJavelin.OnJavelinLanded -= HandleJavelinLanding;

        if (returnCamera)
            OnJavelinLanded?.Invoke();

        OnThrowCompleted?.Invoke(isValid, distance, quality);
    }


    // ====================================
    // RELEASE QUALITY
    // ====================================

    private float CalculateReleaseQuality(
        float distance
    )
    {
        if (distance > 3f)
            return 0.70f;

        if (distance > 1.5f)
            return 0.85f;

        if (distance > 0.5f)
            return 0.95f;

        return 1.00f;
    }


    // ====================================
    // RELEASE QUALITY LABEL
    // ====================================

    private string GetReleaseQualityLabel(
        float distance
    )
    {
        if (distance > 3f)
            return "EARLY";

        if (distance > 1.5f)
            return "SAFE";

        if (distance > 0.5f)
            return "GOOD";

        return "PERFECT";
    }


    // ====================================
    // STABILITY
    // ====================================

    private float CalculateStability(
        float speed
    )
    {
        if (speed <= 8f)
            return 1f;

        if (speed <= 9f)
            return 0.97f;

        return 0.93f;
    }


    // ====================================
    // RESET THROW
    // ====================================

    public void ResetThrow()
    {
        if (flightTimeoutRoutine != null)
        {
            StopCoroutine(flightTimeoutRoutine);
            flightTimeoutRoutine = null;
        }

        if (activeJavelin != null)
        {
            activeJavelin.OnJavelinLanded -=
                HandleJavelinLanding;

            Destroy(activeJavelin.gameObject);

            activeJavelin = null;
        }

        hasThrown = false;

        isPreparing = false;

        throwAngle = 35f;

        releaseQualityLabel = "";

        resultReported = false;

        if (preparationTimer != null)
            preparationTimer.ResetTimer();


    }


    // ====================================
    // PUBLIC PROPERTIES
    // ====================================

    public float CurrentThrowAngle
    {
        get { return throwAngle; }
    }

    public bool HasThrown
    {
        get { return hasThrown; }
    }
}
