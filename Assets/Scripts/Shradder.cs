using Assets.Scripts;
using DefaultNamespace;
using PrimeTween;
using System.Collections;
using TMPro;
using UnityEngine;

public class Shradder : MonoBehaviour
{
    [SerializeField] private Trashcan trashcan;
    [SerializeField] private TMP_Text stateText;
    [SerializeField] private Transform list;
    [SerializeField] private Transform startPoint;
    [SerializeField] private Transform endPoint;
    [SerializeField] private GameObject rechangeButton;

    [SerializeField] private Crank crank;

    [SerializeField] private int maxEnergy = 100;
    public int CurrentEnergy { get; private set; }

    [Header("Базовое время работы (если UpgradeManager отсутствует)")]
    [SerializeField] private float defaultDuration = 5f;

    private State _currentState;
    public State CurrentState
    {
        get => _currentState;
        private set
        {
            _currentState = value;
            UpdateText(value);
        }
    }

    private void Awake()
    {
        CurrentEnergy = maxEnergy;
        CurrentState = State.Idle;
    }

    private void OnEnable()
    {
        LocalizationManager.OnLanguageChanged += RefreshStateText;
    }

    private void Start()
    {
        RefreshStateText();
    }

    private void OnDisable()
    {
        LocalizationManager.OnLanguageChanged -= RefreshStateText;
    }

    private void RefreshStateText()
    {
        UpdateText(CurrentState);
    }

    public void Activate()
    {
        if (CurrentState != State.Idle) return;

        CurrentState = State.Woriking;

        GameServices.Instance.DocumentStorage.RemoveDocument();

        StartCoroutine(ActivateCoroutine());
    }

    public void Rechange()
    {
        CurrentState = State.Idle;
        CurrentEnergy = maxEnergy;
    }

    private IEnumerator ActivateCoroutine()
    {
        list.gameObject.SetActive(true);

        float workDuration = GetCurrentWorkDuration();

        AudioManager.Instance.PlayLoopingSound(AudioManager.Instance.ShradderSound, 0.28f);

        yield return Tween.Position(list, startPoint.position, endPoint.position, duration: workDuration, ease: Ease.InSine);

        AudioManager.Instance.StopLoopingSound(AudioManager.Instance.ShradderSound);

        list.gameObject.SetActive(false);

        CurrentEnergy--;

        trashcan.AddTrash();

        if (CurrentEnergy > 0) CurrentState = State.Idle;
        else CurrentState = State.Discharged;
    }
    private float GetCurrentWorkDuration()
    {
        if (UpgradeManager.Instance != null && UpgradeManager.Instance.shredderSpeedData != null)
        {
            int level = UpgradeManager.Instance.ShredderSpeedLevel;
            return UpgradeManager.Instance.shredderSpeedData.GetValue(level);
        }

        return defaultDuration;
    }

    private void UpdateText(State state)
    {
        if (stateText == null)
            return;

        bool isEnglish = LocalizationManager.Instance != null &&
                         LocalizationManager.Instance.CurrentLanguage == Language.English;

        switch (state)
        {
            case State.Idle:
                stateText.text = isEnglish ? "Idle" : "Простаивает";
                stateText.color = Color.green;
                break;

            case State.Woriking:
                stateText.text = isEnglish ? "Working" : "Работает";
                stateText.color = Color.yellow;
                break;

            case State.Discharged:
                stateText.text = isEnglish ? "Discharged" : "Разряжен";
                stateText.color = Color.red;
                break;
        }
    }

    private void OnMouseEnter()
    {
        stateText.gameObject.SetActive(true);

        if (CurrentState == State.Discharged)
        {
            rechangeButton.SetActive(true);
        }
    }

    private void OnMouseExit()
    {
        stateText.gameObject.SetActive(false);

        if (CurrentState == State.Discharged)
        {
            rechangeButton.SetActive(false);
        }
    }
}
