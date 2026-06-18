using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class NewBehaviourScript : MonoBehaviour
{
    public float timeDelay;

    public UnityEvent tickTimeEvent;

    private void Start()
    {
        Invoke(nameof(TimeTic), timeDelay);
    }

    private void TimeTic()
    {
        tickTimeEvent?.Invoke();

        Invoke(nameof(TimeTic), timeDelay);
    }

    /// <summary>
    /// Disables the object for a specified duration.
    /// </summary>
    /// <param name="durationString">Duration as a string (in seconds).</param>
    public void DisableForDuration(string durationString)
    {
        if (float.TryParse(durationString, out float duration))
        {
            StartCoroutine(DisableTemporarily(duration));
        }
        else
        {
            Debug.LogError($"Invalid duration string: {durationString}");
        }
    }

    private IEnumerator DisableTemporarily(float duration)
    {
        gameObject.SetActive(false); // Отключить текущий объект

        // Найти или создать менеджер для повторного включения
        ReenableManager.Instance.ScheduleReenable(gameObject, duration);

        yield break; // Завершаем корутину
    }
}

public class ReenableManager : MonoBehaviour
{
    private static ReenableManager _instance;
    public static ReenableManager Instance
    {
        get
        {
            if (_instance == null)
            {
                GameObject manager = new GameObject("ReenableManager");
                _instance = manager.AddComponent<ReenableManager>();
                DontDestroyOnLoad(manager);
            }
            return _instance;
        }
    }

    public void ScheduleReenable(GameObject target, float delay)
    {
        StartCoroutine(ReenableAfterDelay(target, delay));
    }

    private IEnumerator ReenableAfterDelay(GameObject target, float delay)
    {
        yield return new WaitForSeconds(delay);
        target.SetActive(true); // Включить объект обратно
    }
}
