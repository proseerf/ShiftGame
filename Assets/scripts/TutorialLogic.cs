using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TutorialLogic : MonoBehaviour
{
    public PauseMenu pauseMenu;

    public TextMeshProUGUI textBox;
    public SubmissionLogicScript submissionLogic;






    private int tutorialStep;
    private bool rightClick = false;
    private bool scroll = false;
    private bool reformed = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift) && tutorialStep == 2)
        {
            pauseMenu.Resume();
            textBox.text = "Now press \"R\" to reform back into a blob";
            tutorialStep = 3;
        }
        if (Input.GetKeyDown(KeyCode.R) && tutorialStep == 3)
        {
            pauseMenu.Resume();
            textBox.text = "Nice! \n Morph back into a prop and head over to the stage.";
            reformed = true;
        }
        if(tutorialStep == 4)
                howToWin();
        if((Input.mouseScrollDelta.y != 0) && (tutorialStep == 4))
        {
            scroll = true;
            if(rightClick)
            {
                howToWin();
            }
        }
        if((submissionLogic.matchPercentage > 25) && (tutorialStep == 6))
        {
            howToDuplicate();
        }
        if (Input.GetKeyDown(KeyCode.X) && (tutorialStep == 7))
        {
            howToWinContinued();
        }
        if(submissionLogic.finished)
        {
            clearInstructions();
        }
    }

    public void howToCopy()
    {
        //Pause phsyics
        pauseMenu.Pause();
        //Show copy explantion
        textBox.text = "Press SHIFT to shapeshift into certain objects";

        // Wait for "Shift"
        tutorialStep = 2;
    }

    // Step 3: swap the hint while standing on the rug (the camera swap trigger)
    public void setOnRug(bool onRug)
    {
        if (tutorialStep != 3 || !reformed)
            return;

        if (onRug)
            textBox.text = "Press \"TAB\" to go to the audience's view.";
        else
            textBox.text = "Nice! \n Morph back into a prop and head over to the stage.";
    }

    public void howToNavigateTheatre()
    {
        if(tutorialStep == 3 && reformed)
        {
            textBox.text = "Your Goal is to cover all of the white/empty space in the screen. \n\n Rotate and size yourself to cover one of the white circles \n\n \"WASD\": move Up/Down/Left/Right\n Hold right click + move mouse: rotate\n Scroll wheel: change size";
            tutorialStep = 4;
        }
    }

    private void howToWin()
    {
            textBox.text = "Your Goal is to cover all of the white/empty space in the screen. \n\n Try orienting and sizing yourself to cover one of the circles \n\n Use \"WASD\" to move Up/Down/Left/Right\n Hold right click and move the mouse to rotate\n Wse the scroll wheel to change size";
        tutorialStep = 6;
    }

    private void howToWinContinued()
    {
        textBox.text = "Awesome, you can now move to cast a new shadow on the scene. Try to fill the whole of the whitespace! \n\n Some levels may require you to go and find another object, you can always press \"TAB\" to return to the backstage!";
    }

    private void howToDuplicate()
    {
        textBox.text = "Press \"X\" to leave a body double in the shadows.\nPress \"C\" to remove the most recent copy";
        tutorialStep = 7;
    }

    public void clearInstructions()
    {
        textBox.text = "";
    }
}
