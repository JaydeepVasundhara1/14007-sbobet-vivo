using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CanvasManager : MonoBehaviour
{
    public GameObject CBTTherapyPanel;
    public GameObject WhatIsCBTPanel;
    public GameObject CognitiveDistortionsPanel;
    public GameObject EssentialCBTTechniquesandToolsPanel;
    public GameObject CognitiveBehavioralTherapyWorksheetsPanel;
    public GameObject SomeMoreCBTInterventionsandExercisesPanel;
    public GameObject CBTManualandWorkbookforYourOwnPracticePanel;
    public GameObject FinalCognitiveBehavioralActivitiesPanel;
    public GameObject AtakehomemessagePanel;
    public GameObject ReferencePanel;


    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (WhatIsCBTPanel.activeSelf || CognitiveDistortionsPanel.activeSelf || EssentialCBTTechniquesandToolsPanel.activeSelf || CognitiveBehavioralTherapyWorksheetsPanel.activeSelf || SomeMoreCBTInterventionsandExercisesPanel.activeSelf
                || CBTManualandWorkbookforYourOwnPracticePanel.activeSelf || FinalCognitiveBehavioralActivitiesPanel.activeSelf || AtakehomemessagePanel.activeSelf || ReferencePanel.activeSelf)
            {
                CBTTherapyPanel.SetActive(true);
                WhatIsCBTPanel.SetActive(false);
                CognitiveDistortionsPanel.SetActive(false);
                EssentialCBTTechniquesandToolsPanel.SetActive(false);
                CognitiveBehavioralTherapyWorksheetsPanel.SetActive(false);
                SomeMoreCBTInterventionsandExercisesPanel.SetActive(false);
                CBTManualandWorkbookforYourOwnPracticePanel.SetActive(false);
                FinalCognitiveBehavioralActivitiesPanel.SetActive(false);
                AtakehomemessagePanel.SetActive(false);
                ReferencePanel.SetActive(false);
            }
            else
            {
                Application.Quit();
            }
        }
    }
}
