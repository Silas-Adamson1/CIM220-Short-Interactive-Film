using TMPro;
using UnityEngine;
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
        player.Play();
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
    }

    private void OnVideoNearEnd()
    {
        Debug.Log("Video is about to end.");
        goodButton.SetActive(true);
        badButton.SetActive(true);
    }

    public void NextGoodClip()
    {
        if (player.length - player.time <= 10f)
        {
            _iterator++;

            player.Stop();
            _clipNearEnd = false;

            currentClip = clips.goodOptions[_iterator];
            ButtonChosen();

            TextChange();
        }
    }

    public void NextBadClip()
    {
        if (player.length - player.time <= 10f)
        {
            _iterator++;

            player.Stop();
            _clipNearEnd = false;

            currentClip = clips.badOptions[_iterator];
            ButtonChosen();

            TextChange();
        }
    }

    void ButtonChosen()
    {
        player.clip = currentClip;
        player.Play();

        goodButton.SetActive(false);
        badButton.SetActive(false);
    }

    void TextChange()
    {
        if (_goodOption == null || _badOption == null)
        {
            Debug.Log("good or bad option text not referenced! buttons will not show text!");
            return;
        }

        _goodOption.text = clips.buttonTexts[_iterator].buttonText[0];
        _badOption.text = clips.buttonTexts[_iterator].buttonText[1];
    }
}
