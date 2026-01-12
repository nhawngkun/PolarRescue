using UnityEngine;

public class uihowtoplay_PolarRescue : UICanvas_PolarRescue
{
    public void back()
    {
        UIManager_PolarRescue.Instance.EnableHowToPlay(false);
        UIManager_PolarRescue.Instance.EnableHome(true);
        SoundManager_PolarRescue.Instance.PlayVFXSound(1);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}
