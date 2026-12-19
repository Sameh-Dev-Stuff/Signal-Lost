using System;
using UnityEngine.EventSystems;
using UnityEngine;
using DG.Tweening;
public class UiButtonAnimation : MonoBehaviour, IPointerEnterHandler,IPointerDownHandler,IPointerUpHandler,IPointerExitHandler
{
    [SerializeField] private float duration = 0.2f;

    [SerializeField] private float hoverScale = 2f;
    [SerializeField] private float clickScale = -1f;
    [SerializeField] private float exitScale = 1f;

    [SerializeField] private Ease hoverEase = Ease.OutElastic;
    [SerializeField] private Ease clickEase = Ease.OutBack;
    [SerializeField] private Ease exitEase = Ease.InCubic;
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.DOKill();
        transform.DOScaleZ(hoverScale, duration).SetEase(hoverEase);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        transform.DOKill();
        transform.DOScaleZ(clickScale, duration / 2f).SetEase(clickEase);
    }
    
    public void OnPointerUp(PointerEventData eventData)
    {
        transform.DOKill();
        transform.DOScaleZ(hoverScale, duration).SetEase(hoverEase);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        transform.DOKill();
        transform.DOScaleZ(exitScale, duration).SetEase(exitEase);
    }
    
    private void OnDestroy()
    {
        transform.DOKill();
    }
}