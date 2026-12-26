
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ReelController : MonoBehaviour
{
    private RectTransform reelStrip;
    private RectTransform[] symbolRects;
    private Image[] symbolImages;

    public bool isSpinning = false;

    [SerializeField] private float stopDuration = 3f;
    [SerializeField] private float symbolSpacing = 100f;

    void Start()
    {
        reelStrip = GetComponent<RectTransform>();

        symbolRects = GetComponentsInChildren<RectTransform>();
        symbolImages = GetComponentsInChildren<Image>();
    }

    public void StartSpin()
    {
        if (isSpinning == false)
        {
            Debug.Log("Spin Started");
            StartCoroutine(SpinAnimation());
        }
        else
        {
            Debug.Log("Already spinning");
        }
    }

    IEnumerator SpinAnimation()
    {
        isSpinning = true;

        float elapsedTime = 0f;
        float startY = reelStrip.anchoredPosition.y;

        float currentSpinSpeed = Random.Range(500f, 800f);

        while (elapsedTime < stopDuration)
        {
            reelStrip.anchoredPosition += new Vector2(
                0,
                currentSpinSpeed * Time.deltaTime
            );

            LoopSymbols();

            elapsedTime += Time.deltaTime;

            yield return null;
        }

        float currentY = reelStrip.anchoredPosition.y;
        float movedDistance = currentY - startY;

        float alignedDistance =
            Mathf.Round(movedDistance / symbolSpacing) * symbolSpacing;

        float targetY = startY + alignedDistance;

        float elapsedSnap = 0f;
        float snapDuration = 0.2f;

        while (elapsedSnap < snapDuration)
        {
            elapsedSnap += Time.deltaTime;

            float t = Mathf.Clamp01(elapsedSnap / snapDuration);
            t = Mathf.SmoothStep(0f, 1f, t);

            float newY = Mathf.Lerp(currentY, targetY, t);

            reelStrip.anchoredPosition = new Vector2(
                reelStrip.anchoredPosition.x,
                newY
            );

            yield return null;
        }

        reelStrip.anchoredPosition = new Vector2(
            reelStrip.anchoredPosition.x,
            targetY
        );

        isSpinning = false;

        Debug.Log("Spin Stopped");
    }

    void LoopSymbols()
    {
        for (int i = 1; i < symbolRects.Length; i++)
        {
            if (reelStrip.anchoredPosition.y +
                symbolRects[i].anchoredPosition.y >= 200f)
            {
                float lowestY = symbolRects[1].anchoredPosition.y;

                for (int j = 2; j < symbolRects.Length; j++)
                {
                    if (symbolRects[j].anchoredPosition.y < lowestY)
                    {
                        lowestY = symbolRects[j].anchoredPosition.y;
                    }
                }

                symbolRects[i].anchoredPosition = new Vector2(
                    symbolRects[i].anchoredPosition.x,
                    lowestY - symbolSpacing
                );
            }
        }
    }

    public Sprite GetCenterSymbol()
    {
        RectTransform maskRect = reelStrip.parent as RectTransform;

        Vector3 maskCenter = maskRect.TransformPoint(maskRect.rect.center);

        Image closestImage = null;
        float closestDistance = Mathf.Infinity;

        foreach (Image symbol in symbolImages)
        {
            float distance = Vector3.Distance(
                symbol.rectTransform.position,
                maskCenter
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestImage = symbol;
            }
        }

        return closestImage.sprite;
    }

    public bool IsSpinning()
    {
        return isSpinning;
    }
}
