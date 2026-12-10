
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameBehaviour : MonoBehaviour
{
    public TextMeshProUGUI HealthText, AmmoText, HostageText;

    private int _itemsCollected = 0;
    private int _playerHP = 50;
    private int _ammoCount = 30;
    private int _HostageCount = 0;
    public int MaxAmmo = 30;
    private string _AmmoBaseText;
    private string _HealthBaseText;
    private string _HostageBaseText;

    private float _healthTimer = 0f;

    public GameObject GameOverPanel;
    public GameObject VictoryPanel;

    private bool _gameOver = false;
    private bool _victory = false;
    public void Reload()
    {
        Ammo = MaxAmmo;
    }
    void GameOver()
    {
        _gameOver = true;

        GameOverPanel.SetActive(true);

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    

    public int Hostage
    {
        get { return _HostageCount; }
        set
        {
            _HostageCount = value;
            UpdateText(HostageText, _HostageBaseText, _HostageCount);
            Victory();
        }
    }
    void Victory()
    {
        if (_HostageCount == 3)
        {
            _victory = true;
            VictoryPanel.SetActive(true);

            Time.timeScale = 0f;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    public int Health
    {
        get { return _playerHP; }
        set
        {
            _playerHP = Mathf.Clamp(value, 0, 50);
            UpdateText(HealthText, _HealthBaseText, _playerHP);
        }
    }

    public int Ammo
    {
        get { return _ammoCount; }
        set
        {
            _ammoCount = value;
            UpdateText(AmmoText, _AmmoBaseText, _ammoCount);
        }
    }

    public void Start()
    {
        Time.timeScale = 1f;

        GameOverPanel.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        _HealthBaseText = HealthText.text;
        UpdateText(HealthText, _HealthBaseText, _playerHP);

        _AmmoBaseText = AmmoText.text;
        UpdateText(AmmoText, _AmmoBaseText, _ammoCount);

        _HostageBaseText = HostageText.text;
        UpdateText(HostageText, _HostageBaseText, _HostageCount);
    }

    void UpdateText(TextMeshProUGUI whichText, string baseText, int value)
    {
        whichText.text = baseText + value;
    }

    void Update()
    {
        if (_gameOver) return;

        _healthTimer += Time.deltaTime;

        if (_healthTimer >= 2f)
        {
            Health --;
            _healthTimer = 0f;
        }

        if (Health <= 0)
        {
            Health = 0;
            GameOver();
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
