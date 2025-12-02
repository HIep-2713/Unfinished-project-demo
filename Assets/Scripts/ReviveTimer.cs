using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ReviveTimer : MonoBehaviour
{
    public Image circleImage;       // hình tròn (Revive_circle)
    public float countdownTime = 3; // th?i gian ??m ng??c (giây)

    private void OnEnable()
    {
        if (circleImage != null)
            circleImage.fillAmount = 1;

        StartCoroutine(StartCountdown());
    }

    private IEnumerator StartCountdown()
    {
        float t = 0;
        while (t < countdownTime)
        {
            t += Time.deltaTime;
            if (circleImage != null)
                circleImage.fillAmount = Mathf.Lerp(1, 0, t / countdownTime);

            yield return null;
        }

        // ? H?t th?i gian thì sang GameOver
        GS.Instance.SkipRevive();
    }
}
