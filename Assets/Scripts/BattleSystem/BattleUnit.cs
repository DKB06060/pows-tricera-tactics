using System;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections;

public class BattleUnit : MonoBehaviour
{
    [SerializeField] bool isPlayerUnit;

    public Pow Pow { get; set; }

    Image image;
    Vector3 originalPos;
    Color originalColor;

    private void Awake()
    {
        image = GetComponent<Image>();
        originalPos = image.transform.localPosition;
        originalColor = image.color;
    }

    public void Setup(Pow pow)
    {
        Pow = pow;

        /*Pow = new Pow(_base, level);*/

        if (isPlayerUnit)
        {
            image.sprite = Pow.Base.BackSprite;
        }
        else
        {
            image.sprite = Pow.Base.FrontSprite;
        }

        image.color = originalColor;

        PlayEnterAnimation();
    }

    public void PlayEnterAnimation()
    {
        if (isPlayerUnit)
        {
            image.transform.localPosition = new Vector3(-1500f, originalPos.y);
        }

        else
        {
            image.transform.localPosition = new Vector3(1500f, originalPos.y);
        }

        image.transform.DOLocalMoveX(originalPos.x, 1.5f);
    }

    public void PlayAttackAnimation()
    {
        var sequence = DOTween.Sequence();

        if (isPlayerUnit)
        {
            sequence.Append(image.transform.DOLocalMoveX(originalPos.x + 50f, 0.25f));
        }
        else
        {
            sequence.Append(image.transform.DOLocalMoveX(originalPos.x - 50f, 0.25f));
        }

        sequence.Append(image.transform.DOLocalMoveX(originalPos.x, 0.25f));
    }

    public void PlayHitAnimation()
    {
        StartCoroutine(FlashGrayRoutine(0.1f));
    }

    IEnumerator FlashGrayRoutine(float duration)
    {
        StopCoroutine(nameof(FlashGrayRoutine));
        image.color = Color.gray;

        yield return new WaitForSeconds(duration);

        image.color = Color.white;
    }

    public void PlayFaintAnimation()
    {
        var sequence = DOTween.Sequence();
        float duration = 0.5f;
        float startAlpha = image.color.a;

        sequence.Append(image.transform.DOLocalMoveY(originalPos.y - 500f, duration));
        sequence.Join(DOTween.To(
            () => startAlpha,
            alpha =>
            {
                Color c = image.color;
                c.a = alpha;
                image.color = c;
            },
            0f,
            duration
        ));
    }
}