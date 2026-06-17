using R3;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MyCreateStreamsDemo : MonoBehaviour
{
    [SerializeField]
    private Button m_RangeButton;

    [SerializeField]
    private Button m_TimerButton;

    [SerializeField]
    private Button m_IntervalToggleButton;

    [SerializeField]
    private TextMeshProUGUI m_IntervalToggleLabel;

    [SerializeField]
    private Button m_SubjectButton;

    [SerializeField]
    private Button m_EventButton;

    [SerializeField]
    private TextMeshProUGUI m_LogText;

    private readonly Subject<string> m_Subject = new();

    private event Action<int> LegacyScoreEvent;

    private readonly Queue<string> m_LogLines = new();
    private IDisposable m_IntervalSubscription;
    private int m_SubjectCount;
    private int m_LegacyScore;

    private void Start()
    {
        m_RangeButton.OnClickAsObservable().Subscribe(
            _ => Observable.Range(1, 3).Subscribe
            (
                x => Log($"Range: {x}"),
                result => Log($"완료: {result}")
            )
            ).AddTo(this);

        m_TimerButton.OnClickAsObservable().Subscribe(
            _ => Observable.Timer(TimeSpan.FromSeconds(2)).Subscribe
            (
                _ => Log($"2초 경과")
            )
            ).AddTo(this);

        m_IntervalToggleButton.OnClickAsObservable().Subscribe(
            _ =>
            {
                int tick = 0;
                if (m_IntervalSubscription == null)
                {
                    Observable.Interval(TimeSpan.FromSeconds(1)).Subscribe(_ =>
                    Log($"Interval {tick}"));
                    SetToggleLabel("Interval 중지");
                }
                else
                {
                    m_IntervalSubscription.Dispose();
                    m_IntervalSubscription = null;
                    
                }
            }
            ).AddTo(this);
    }
    private void SetToggleLabel(string text)
    {
        if (m_IntervalToggleLabel != null)
            m_IntervalToggleLabel.text = text;
    }

    private void Log(string message)
    {
        m_LogLines.Enqueue(message);
        while (m_LogLines.Count > 7)
            m_LogLines.Dequeue();
        if (m_LogText != null)
            m_LogText.text = string.Join("\n", m_LogLines);
    }

    private void OnDestroy()
    {
        m_Subject.Dispose();
    }
}
