using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Celestial bridge title sequence. Animate built bridge segments, fly the camera
/// toward the door, open both hinged leaves and fade to the sample world.
/// </summary>
public class CelestialBridgeMenu : MonoBehaviour
{
    [Header("Generated scene references")]
    public Transform[] bridgeSegments;
    public Transform leftDoorHinge;
    public Transform rightDoorHinge;
    public Camera sequenceCamera;

    [Header("Timeline")]
    [Min(0.05f)] public float revealDuration = 0.7f;
    [Min(0f)] public float intervalBetweenSegments = 0.13f;
    [Min(0.05f)] public float cameraTravelDuration = 3f;
    [Min(0.05f)] public float doorOpenDuration = 1.7f;
    [Min(0.05f)] public float fadeDuration = 1f;
    public string gameplaySceneName = "02_World";

    private enum Phase { Revealing, WaitingForInput, Traveling, Opening, Loading }
    private Phase phase = Phase.Revealing;
    private float fadeAmount;
    private Texture2D whiteTexture;

    private void Awake()
    {
        whiteTexture = new Texture2D(1, 1);
        whiteTexture.SetPixel(0, 0, Color.white);
        whiteTexture.Apply();
    }

    private void Start()
    {
        StartCoroutine(PlaySequence());
    }

    private void Update()
    {
        if (phase == Phase.WaitingForInput && GameInput.ConfirmPressed)
            StartCoroutine(EnterWorld());
    }

    private IEnumerator PlaySequence()
    {
        phase = Phase.Revealing;
        if (bridgeSegments != null)
        {
            foreach (Transform segment in bridgeSegments)
                if (segment != null) segment.gameObject.SetActive(false);

            foreach (Transform segment in bridgeSegments)
            {
                if (segment != null) StartCoroutine(Reveal(segment));
                yield return new WaitForSeconds(intervalBetweenSegments);
            }
        }
        yield return new WaitForSeconds(revealDuration);
        phase = Phase.WaitingForInput;
    }

    private IEnumerator Reveal(Transform segment)
    {
        Vector3 targetPosition = segment.position;
        Vector3 targetScale = segment.localScale;
        segment.position = targetPosition + Vector3.down * 2.5f;
        segment.localScale = new Vector3(targetScale.x, 0.01f, targetScale.z);
        segment.gameObject.SetActive(true);

        for (float elapsed = 0; elapsed < revealDuration; elapsed += Time.deltaTime)
        {
            float t = Mathf.SmoothStep(0f, 1f, elapsed / revealDuration);
            segment.position = Vector3.Lerp(targetPosition + Vector3.down * 2.5f, targetPosition, t);
            segment.localScale = Vector3.Lerp(new Vector3(targetScale.x, 0.01f, targetScale.z), targetScale, t);
            yield return null;
        }
        segment.position = targetPosition;
        segment.localScale = targetScale;
    }

    private IEnumerator EnterWorld()
    {
        phase = Phase.Traveling;
        if (sequenceCamera != null)
        {
            Transform view = sequenceCamera.transform;
            Vector3 start = view.position;
            Vector3 end = new Vector3(0f, 2.6f, 25f);
            Quaternion initialRotation = view.rotation;
            Quaternion endRotation = Quaternion.LookRotation(Vector3.forward, Vector3.up);
            for (float elapsed = 0; elapsed < cameraTravelDuration; elapsed += Time.deltaTime)
            {
                float t = Mathf.SmoothStep(0f, 1f, elapsed / cameraTravelDuration);
                view.position = Vector3.Lerp(start, end, t);
                view.rotation = Quaternion.Slerp(initialRotation, endRotation, t);
                yield return null;
            }
            view.position = end;
            view.rotation = endRotation;
        }

        phase = Phase.Opening;
        Quaternion leftInitial = leftDoorHinge != null ? leftDoorHinge.localRotation : Quaternion.identity;
        Quaternion rightInitial = rightDoorHinge != null ? rightDoorHinge.localRotation : Quaternion.identity;

        for (float elapsed = 0; elapsed < doorOpenDuration; elapsed += Time.deltaTime)
        {
            float t = Mathf.SmoothStep(0f, 1f, elapsed / doorOpenDuration);
            if (leftDoorHinge != null) leftDoorHinge.localRotation = leftInitial * Quaternion.Euler(0f, -100f * t, 0f);
            if (rightDoorHinge != null) rightDoorHinge.localRotation = rightInitial * Quaternion.Euler(0f, 100f * t, 0f);
            yield return null;
        }

        phase = Phase.Loading;
        AsyncOperation load = SceneManager.LoadSceneAsync(gameplaySceneName);
        if (load == null)
        {
            Debug.LogError("Missing gameplay scene in Build Settings: " + gameplaySceneName);
            yield break;
        }
        load.allowSceneActivation = false;
        for (float elapsed = 0; elapsed < fadeDuration; elapsed += Time.deltaTime)
        {
            fadeAmount = Mathf.Clamp01(elapsed / fadeDuration);
            yield return null;
        }
        fadeAmount = 1f;
        while (load.progress < 0.9f) yield return null;
        load.allowSceneActivation = true;
    }

    private void OnGUI()
    {
        if (phase == Phase.WaitingForInput)
        {
            GUIStyle style = new GUIStyle(GUI.skin.label);
            style.alignment = TextAnchor.MiddleCenter;
            style.fontSize = Mathf.Clamp(Screen.height / 22, 17, 40);
            style.normal.textColor = Color.white;
            GUI.Label(new Rect(0f, Screen.height * 0.76f, Screen.width, 80f), "CLICK OR PRESS ENTER TO BEGIN", style);
        }
        if (fadeAmount > 0f && whiteTexture != null)
        {
            GUI.depth = -100;
            Color old = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, fadeAmount);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), whiteTexture);
            GUI.color = old;
        }
    }

    private void OnDestroy()
    {
        if (whiteTexture != null) Destroy(whiteTexture);
    }
}
