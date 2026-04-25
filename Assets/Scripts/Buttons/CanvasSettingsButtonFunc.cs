using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CanvasSettingsButtonFunc : MonoBehaviour
{
    public GamePausing gamePausing;
    public GameSettings gameSettings;
    public MusicRandomizer musicRandomizer;

    public void ButtonContinue()
    {
        gameSettings.settingsMenuUI.SetActive(false);
        gamePausing.pauseMenuUI.SetActive(true);
    }

    public void ButtonSkipMusic()
    {
        musicRandomizer.StopCurrentMusicAndPlayNext();
    }
}
