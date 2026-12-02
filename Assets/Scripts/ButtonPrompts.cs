using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class ButtonPrompts : MonoBehaviour
{
    [SerializeField] VideoPlayer player;
    private VideoClip currentClip;
    private float _secondsBeforeEnd = 2.0f;
    private bool _clipNearEnd = false;

    GameObject goodButton;
    TextMeshProUGUI _goodOption;
    GameObject badButton;
    TextMeshProUGUI _badOption;

    [SerializeField] FilmClipScriptableObjects clips;

    private int _iterator;

    private void Awake()
    {
        currentClip = clips.openingClip;

        if (player == null)
        {
            return;
        }

        player.clip = currentClip;
    }

    private void Update()
    {
        if (player.isPlaying && !_clipNearEnd && player.length > 0)
        {
            double timeRemaining = player.length - player.time;

            if (timeRemaining <= _secondsBeforeEnd)
            {
                _clipNearEnd = true;
                OnVideoNearEnd();
            }
        }

        if (_goodOption == null || _badOption == null)
        {
            Debug.Log("good or bad option text not referenced! buttons will not show text!");
            return;
        }

        _goodOption.text = clips.buttonTexts[_iterator].buttonText[0];
        _badOption.text = clips.buttonTexts[_iterator].buttonText[1];
    }

    private void OnVideoNearEnd()
    {
        Debug.Log("Video is about to end.");
        goodButton.SetActive(true);
        badButton.SetActive(true);
    }

    public void NextGoodClip()
    {
        _iterator++;
        currentClip = clips.goodOptions[_iterator];
        player.clip = currentClip;
        goodButton.SetActive(false);
        badButton.SetActive(false);
    }

    public void NextBadClip()
    {
        _iterator++;
        currentClip = clips.badOptions[_iterator];
        player.clip = currentClip;
        goodButton.SetActive(false);
        badButton.SetActive(false);
    }
}
