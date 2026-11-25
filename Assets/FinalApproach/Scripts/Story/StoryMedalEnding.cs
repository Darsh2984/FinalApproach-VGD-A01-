using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// ==================================================
// STORY MEDAL ENDING
// The staged ending: a framed photo of Mom on a dark wall,
// and the gold medal that lowers onto the frame and hangs
// there, the way Adam said he would. Built entirely from UI
// images by StoryContentBuilder (photo and medal sprites are
// generated), so it needs no external art.
//
// Sequence: medal drops -> title fades in -> body text ->
// menu button. StadiumStoryHook plays it after the final
// throw, then fills in the words.
// ==================================================
public class StoryMedalEnding : MonoBehaviour
{
    [Header("UI (wired by StoryContentBuilder)")]
    public RectTransform medal;          // The medal group (disc + ribbon)
    public RectTransform medalHome;      // Where it rests: top of the frame
    public Image fadeBlack;              // Full-screen black used for the fade
    public TMP_Text endingTitle;
    public TMP_Text endingBody;
    public GameObject menuButton;

    [Header("Timing")]
    public float fadeSeconds = 1.5f;
    public float medalDropSeconds = 2.5f;
    public float holdAfterDrop = 1.5f;
    public float textFadeSeconds = 1.2f;

    private void Awake()
    {
        // Hidden until the final throw completes. The black layer
        // starts opaque so the reveal feels like a curtain lift.
        if (medal != null) medal.gameObject.SetActive(false);
        if (endingTitle != null) endingTitle.gameObject.SetActive(false);
        if (endingBody != null) endingBody.gameObject.SetActive(false);
        if (menuButton != null) menuButton.SetActive(false);

        if (fadeBlack != null)
        {
            fadeBlack.gameObject.SetActive(true);
            Color c = fadeBlack.color;
            fadeBlack.color = new Color(c.r, c.g, c.b, 1f);
        }
    }

    public IEnumerator PlayRoutine()
    {
        // Curtain lift: the dark wall, her photo, the empty frame.
        if (fadeBlack != null)
        {
            yield return Fade(fadeBlack, 1f, 0f, fadeSeconds);
            fadeBlack.gameObject.SetActive(false);
        }

        // The medal appears above the frame, then lowers onto it.
        medal.gameObject.SetActive(true);
        Vector3 start = medalHome.anchoredPosition + new Vector2(0, 600);
        medal.anchoredPosition = start;

        float t = 0f;
        while (t < medalDropSeconds)
        {
            t += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, t / medalDropSeconds);
            medal.anchoredPosition =
                Vector3.Lerp(start, medalHome.anchoredPosition, k);
            yield return null;
        }
        medal.anchoredPosition = medalHome.anchoredPosition;

        // A quiet beat: the medal hangs on her photo.
        yield return new WaitForSeconds(holdAfterDrop);

        // Then the words.
        endingTitle.gameObject.SetActive(true);
        yield return FadeText(endingTitle, 0f, 1f, textFadeSeconds);

        endingBody.gameObject.SetActive(true);
        yield return FadeText(endingBody, 0f, 1f, textFadeSeconds);

        menuButton.SetActive(true);
    }

    private IEnumerator Fade(Image image, float from, float to,
        float seconds)
    {
        float t = 0f;
        Color c = image.color;
        while (t < seconds)
        {
            t += Time.deltaTime;
            float a = Mathf.Lerp(from, to, t / seconds);
            image.color = new Color(c.r, c.g, c.b, a);
            yield return null;
        }
        image.color = new Color(c.r, c.g, c.b, to);
    }

    private IEnumerator FadeText(TMP_Text text, float from, float to,
        float seconds)
    {
        float t = 0f;
        Color c = text.color;
        while (t < seconds)
        {
            t += Time.deltaTime;
            float a = Mathf.Lerp(from, to, t / seconds);
            text.color = new Color(c.r, c.g, c.b, a);
            yield return null;
        }
        text.color = new Color(c.r, c.g, c.b, to);
    }
}
