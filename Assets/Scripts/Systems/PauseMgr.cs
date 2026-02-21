using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PauseMgr : MonoBehaviour
{
    private int Timer;
    public int InputLag;
    public bool Ready;
    public bool Paused;
    public int Selection;
    public GameObject Canvas;
    public GameObject resume;
    public GameObject Options;
    public GameObject Quit;
    public GameObject OptionMenu;
    public GameObject DEBUG;
    public bool debug;
    public Color32 Selected;
    public Color32 UnSelected;
    public Color32 CONFIRMED;

    // Start is called before the first frame update
    void Start()
    {
        Ready = true;

    }

    // Update is called once per frame
    void Update()
    {
        debug = DEBUG.GetComponent<DebugManager>().DEBUG;

        if (Ready)
        {
            if (Object.FindAnyObjectByType<PlayerInput>().Option_down == true && Time.timeScale == 1)
            {
                Pause();
            }

            if (Timer == -1)
            {
                if (Paused == true)
                {
                    if (Selection == 2)
                    {
                        if (FindAnyObjectByType<PlayerInput>().O_down == true)
                        {
                            Selection = 5;
                            Timer = InputLag;
                        }
                    }
                    if (Selection <= 3)
                    {

                        if (FindAnyObjectByType<PlayerInput>().DY_dir == 1)
                        {
                            if (Selection != 0)
                            {
                                Selection -= 1;
                                Timer = InputLag;
                            }
                            else
                            {
                                Selection = 3;
                                Timer = InputLag;
                            }
                        }
                        if (FindAnyObjectByType<PlayerInput>().DY_dir == -1)
                        {
                            if (Selection != 0)
                            {
                                Selection += 1;
                                Timer = InputLag;
                            }
                            else
                            {
                                Selection = 1;
                                Timer = InputLag;
                            }
                        }
                    }

                }
            }
        }

        if (Selection < 0)
        {
            Selection = 3;
        }
        if (Selection == 4)
        {
            Selection = 1;
        }

        if (Selection == 1)
        {
            resume.GetComponent<TMPro.TextMeshProUGUI>().color = Selected;
            if (FindAnyObjectByType<PlayerInput>().O_down == true)
            {
                Resume();
            }
        }
        else
        {
            resume.GetComponent<TMPro.TextMeshProUGUI>().color = UnSelected;
        }

        if (Selection == 2)
        {
            Options.GetComponent<TMPro.TextMeshProUGUI>().color = Selected;
        }
        else
        {
            Options.GetComponent<TMPro.TextMeshProUGUI>().color = UnSelected;
        }
        if (Selection == 3)
        {
            Quit.GetComponent<TMPro.TextMeshProUGUI>().color = Selected;
            if (FindAnyObjectByType<PlayerInput>().O_down == true)
            {
                quit();
            }
        }
        else
        {
            Quit.GetComponent<TMPro.TextMeshProUGUI>().color = UnSelected;
        }


        if (Selection == 5)
        {
            resume.SetActive(false);
            Options.SetActive(false);
            Quit.SetActive(false);
            OptionMenu.SetActive(true);
            

            if (!debug)
            {
                OptionMenu.GetComponent<TMPro.TextMeshProUGUI>().color = Selected;

                if (FindAnyObjectByType<PlayerInput>().O_down == true)
                {
                    if(Timer == -1)
                    {
                        DEBUG.GetComponent<DebugManager>().DEBUG = true;
                        Timer = InputLag;
                    }
                }
            }

            if (debug)
            {
                OptionMenu.GetComponent<TMPro.TextMeshProUGUI>().color = CONFIRMED;
                if (FindAnyObjectByType<PlayerInput>().O_down == true)
                {
                    if (Timer == -1)
                    {
                        DEBUG.GetComponent<DebugManager>().DEBUG = false;
                        Timer = InputLag;
                    }
                }
            }

            if (FindAnyObjectByType<PlayerInput>().X_down == true)
            {
                Selection = 2;
            }


        }
        else
        {
            resume.SetActive(true);
            Options.SetActive(true);
            Quit.SetActive(true);
            OptionMenu.SetActive(false);
        }

        if (Timer > 0)
        {
            Timer -= 1;
        }
        if (Timer == 0)
        {
            Ready = true;
        }
        if (Paused)
        {
            if (Timer == 0)
            {
                Timer = -1;
            }
        }

    }

    void Pause()
    {
        Paused = true;
        Time.timeScale = 0;
        Canvas.SetActive(true);
        Selection = 1;
        Ready = false;
        Timer = InputLag;
        return;
    }
    void Resume()
    {
        Paused = false;
        Time.timeScale = 1;
        Canvas.SetActive(false);
        Timer = InputLag;
        Selection = 0;
        return;
    }

    public void quit()
    {
        Application.Quit();

    }

}
