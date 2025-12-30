using UnityEngine;
using DG.Tweening;

public class KeyBoardManager : MonoBehaviour
{
    [Header("Keyboard Positions")]
    public float hiddenY = -8.5f;
    public float shownY = -3.15f;
    public float moveDuration = 0.35f;

    private Transform keyboardTransform;
    private Tween moveTween;

    void Awake()
    {
        keyboardTransform = transform; 
    }

    public void ShowKeyboard()
    {
        if (keyboardTransform == null)
        {
            Debug.LogWarning("KeyBoardManager: keyboardTransform is null.");
            return;
        }

        if (moveTween != null) moveTween.Kill();

        moveTween = keyboardTransform
            .DOLocalMoveY(shownY, moveDuration)
            .SetEase(Ease.OutCubic);
    }
    public void OnCloseButtonClick()
    {
        if (moveTween != null) moveTween.Kill();

        moveTween = keyboardTransform
            .DOLocalMoveY(hiddenY, moveDuration)
            .SetEase(Ease.InCubic);
    }
}
