using System;
using System.Collections;
using System.Collections.Generic;
using AAMVC.Unity;
//using UnityEditor.Experimental.GraphView; // this causes crashe on Build "are you missing an assembly reference?" 
using UnityEngine;

public class Z_LightCtrl : MonoBehaviour
{
    private int globalFPS = 30; // must match Application.targetFrameRate = 30;
    
    private AAMVC.Unity.ApplicationControl appControl;
    private AppConfig appConfig;
    private AppConfig.Config config;
    private LogTextCtrl logTextCtrl;
    
    public float percentageOfRegionToActivate = 0.25f;
    
    private bool initComplete = false;
    //private static int maxNumberOfLights = 50;

    //private GameObject[] lights = new GameObject[maxNumberOfLights];
    //private Z_InidivdualLightCtrl[] z3SingleLightCtrl = new Z_InidivdualLightCtrl[maxNumberOfLights];
    //private int actualNumberOfLights = 0;

    private static int actualNumberOfTrees = 3;
    public GameObject[] treeObj = new GameObject[actualNumberOfTrees];
    private TreeOrg[] treeOrg = new TreeOrg[actualNumberOfTrees];
    public GameObject globeObj;
    private TreeGlobeCtrl treeGlobeCtrl;
    
    //public GameObject relayLightCollectionObj;
    //private TreePartOrg relayCtrl;

    private float highValue = 98f;
    private float lowValue = 0f;

    private float minXPosn = 999f;
    private float maxXPosn = -999f;
    
    private float minYPosn = 999f;
    private float maxYPosn = -999f;

    // **************** Reactive  mode
    private static int maxNumberOfRegions = 50;
    private int actualNumberOfRegions = 8;
    public bool[] regionIsActivated = new bool[maxNumberOfRegions];
    public float[] regionPosition = new float[maxNumberOfRegions];
    private int reactiveLightActivationTimingOn = 25;
    private int reactiveLightActivationTimingOff = 50;
    //private int typicalAnimationTime = 40; // this used to 80
    
    // **************** Ambient mode
    private int waitAndResumeAmbientTimer = 0;
    private bool waitAndResumeAmbient = false;
    private bool ambientAnimationIsActive = false;
    private int ambientAnimationTimer = 0;

    // **************** ping pong mode
    //private static int pingPongAnimationSequenceLength = 16;
    //private int[] pingPongAnimationSequence = new int[pingPongAnimationSequenceLength];
    //private int pingpongCurrentIndex = 0;
    
    

    // **************** testing testing...
    private bool toggleLightBoxTest = false;
    
    private void Awake()
    {
        appControl = AAMVC.Unity.ApplicationControl.Instance;
        appConfig = AppConfig.Instance;
        //if (globalFPS == 60)
        //    typicalAnimationTime = 80;

        logTextCtrl = LogTextCtrl.Instance;
    }
    
    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < actualNumberOfTrees; ++i)
        {
            treeOrg[i] =treeObj[i].GetComponent<TreeOrg>();
        }
        /*
        int i;
        for (i = 0; i < maxNumberOfRegions; ++i)
        {
            regionIsActivated[i] =false;
            
        }

        i = 0;
        pingPongAnimationSequence[i] = 61; //insist on
        i += 1;
        pingPongAnimationSequence[i] = 145; //customer 
        i += 1;
        pingPongAnimationSequence[i] = 97; // bias for action
        i += 1;
        pingPongAnimationSequence[i] = 161; // dive deep
        i += 1;
        pingPongAnimationSequence[i] = 105; // invest and simplify
        i += 1;
        pingPongAnimationSequence[i] = 169; //strive to be earths
        i += 1;
        pingPongAnimationSequence[i] = 73; // are right a lot
        i += 1;
        pingPongAnimationSequence[i] = 193; //owner
        i += 1;
        pingPongAnimationSequence[i] = 81; //earn trust
        i += 1;
        
        pingPongAnimationSequence[i] = 201; // deliverer results
        i += 1;
        pingPongAnimationSequence[i] = 93; // frugality
        i += 1;
        pingPongAnimationSequence[i] = 173; // hire and dev
        i += 1;
        pingPongAnimationSequence[i] = 121; // success and scale 
        i += 1;
        pingPongAnimationSequence[i] = 205; // have backbone and commit
        i += 1;
        pingPongAnimationSequence[i] = 149; // think big
        i += 1;
        pingPongAnimationSequence[i] = 181; // learn
        */
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!initComplete)
            return;


        for (int i = 0; i < actualNumberOfTrees; i++)
        {
            treeOrg[i].checkForColorChanges();
        }

        treeGlobeCtrl.checkForColorChanges();
        
        /*
        for (int i = 0; i < actualNumberOfLights; ++i)
        {
            byte newValue = 0;
            if (z3SingleLightCtrl[i].isDirty())
            {
                z3SingleLightCtrl[i].updateFeedback();
                float retrieveBrightnessFromLight = z3SingleLightCtrl[i].getHighestBrightness();
                newValue = (byte)Math.Floor((retrieveBrightnessFromLight/100f) * 255);
                appControl.updateIndividualArtNetValue(z3SingleLightCtrl[i].DMXStartChannel, newValue);
            }

            /*
            if (z3SingleLightCtrl[i].isAmazonLogo) // override all amazon logo lights to always be on full value:
            {
                newValue = (byte)Math.Floor((highValue/100f) * 255);
                appControl.updateIndividualArtNetValue(z3SingleLightCtrl[i].DMXChannel, newValue);
            }*/
        //}

        /*
        if (ambientAnimationIsActive)
        {
            ambientAnimationTimer += 1;
            checkAmbientMode();
        }
        */
        
        if (waitAndResumeAmbient)
        {
            waitAndResumeAmbientTimer += 1;
            if (waitAndResumeAmbientTimer > 180)
            {
                waitAndResumeAmbient = false;
                ambientAnimationIsActive = true;
            }
        }
    }

    public void updateAllTreeColorsTo(int whichColorChannel, Color whichColor0, Color whichColor1)
    {
        for (int i = 0; i < actualNumberOfTrees; i++)
        {
            treeOrg[i].updateColorsTo(whichColorChannel, whichColor0, whichColor1);
        }
    }
    
    public void updateSpecificTreeColorsTo(int whichTreeIndex, Color whichColor0, Color whichColor1)
    {
        for (int i = 0; i < actualNumberOfTrees; i++)
        {
            if (i == whichTreeIndex)
            {
                treeOrg[i].updateColorsTo(0, whichColor0, whichColor0); // trunk
                treeOrg[i].updateColorsTo(1, whichColor1, whichColor1); // canopy
                treeOrg[i].updateColorsTo(2, whichColor1, whichColor1); // globe
            }
        }
    }

    public void updateTreeTrunkColorTo(int whichTreeIndex, Color whichColor0, Color whichColor1)
    {
        treeOrg[whichTreeIndex].updateColorsTo(0, whichColor0, whichColor1); // trunk
    }

    public void updateTreeCanopyColorTo(int whichTreeIndex, Color whichColor0, Color whichColor1)
    {
        treeOrg[whichTreeIndex].updateColorsTo(1, whichColor0, whichColor1); // canopy
    }

    public void updateTreeGlobeColorTo(int whichTreeIndex, Color whichColor0)
    {
        //treeOrg[whichTreeIndex].updateColorsTo(2, whichColor0, whichColor0); // globe
        
        treeGlobeCtrl.updateColorsTo(whichTreeIndex, whichColor0);
    }

    public void startAmbientGlobeSparkle()
    {
        treeGlobeCtrl.startAmbientSparkles();
    }

    public void startAmbientGlobeSparkleSlow()
    {
        treeGlobeCtrl.startAmbientSparklesSlow();
    }

    public void stopAmbientGlobeSparkle()
    {
        treeGlobeCtrl.stopAmbientSparkles();
    }
    public void startWaveGlobeSparkle()
    {
        treeGlobeCtrl.startSparkleWave();
    }
    
    public void turnOffAllLights()
    {
        fadeOutAllLights();
    }

    public void turnOffSpotLights()
    {
        treeGlobeCtrl.turnOffSpotLights();
    }
    
    
    public void turnOnAllLights()
    {
        fadeInAllLights();
    }
    
    public void adjustFarSensingStatus(bool doActivateLeft, bool doActivateRight)
    {
        treeGlobeCtrl.adjustFarSensingStatus(doActivateLeft, doActivateRight);
        
    }

    public void toggleAllLightboxesOrLightsOn()
    {
        toggleLightBoxTest = !toggleLightBoxTest;

        if (toggleLightBoxTest)
        {
            showAllLightBoxTest();
        }
        else
        {
            showAllLightStripTest();
        }
    }

    private void illuminateLogo()
    {
        /*
        for (int i = 0; i < actualNumberOfLights; ++i)
        {
            if (z3SingleLightCtrl[i].isAmazonLogo)
            {
                z3SingleLightCtrl[i].animateAmbientValueTo(highValue, typicalAnimationTime);
                z3SingleLightCtrl[i].animateHighlightValueTo(0, typicalAnimationTime);
            }
        }*/
    }

    
    public void fadeOutAllLightsIgnoringReactive()
    {
        if (!initComplete)
            return;

        /*
        for (int i = 0; i < actualNumberOfLights; ++i)
        {
            if (z3SingleLightCtrl[i].isAmazonLogo) // except for logo!
            {
                z3SingleLightCtrl[i].animateAmbientValueTo(highValue, typicalAnimationTime);
            }
            else
            {
                z3SingleLightCtrl[i].reactingOff = true;
                z3SingleLightCtrl[i].reactingOn = false;
                z3SingleLightCtrl[i].animateAmbientValueTo(lowValue, typicalAnimationTime);
            }
        }*/
    }
    
    private void fadeOutAllLights()
    {
        if (!initComplete)
            return;

        for (int i = 0; i < actualNumberOfTrees; ++i)
        {
            treeOrg[i].fadeOutAllLights();
        }
        
        treeGlobeCtrl.fadeOutAllLights();
        
    }

    private void fadeInAllLights()
    {
        if (!initComplete)
            return;

        for (int i = 0; i < actualNumberOfTrees; ++i)
        {
            treeOrg[i].fadeInAllLights();
        }
        
        treeGlobeCtrl.fadeInAllLights();
        /*
        for (int i = 0; i < actualNumberOfLights; ++i)
        {
            z3SingleLightCtrl[i].animateAmbientValueTo(highValue, typicalAnimationTime);
            //z3SingleLightCtrl[i].animateHighlightValueTo(0, typicalAnimationTime);
        }*/
    }
    
    private void showAllLightBoxTest()
    {
        if (!initComplete)
            return;
    }
    
    private void showAllLightStripTest()
    {
        if (!initComplete)
            return;
    }

    
    #region initialization
    

    public void initLights()
    {
        config = appConfig.GetConfig;
        sortLightObjects();
        initComplete = true;
        fadeOutAllLights();
    }
    
    private void sortLightObjects()
    {
        int totalLights = 0;
        for (int i = 0; i < actualNumberOfTrees; ++i)
        {
            totalLights = treeOrg[i].sortLightObjects(i);
            logTextCtrl.logText("[LightCtrl] total lights in tree "+i+" = "+ totalLights, true);
        }

        treeGlobeCtrl = globeObj.GetComponent<TreeGlobeCtrl>();
        totalLights = treeGlobeCtrl.organizeAttachedLights();
        logTextCtrl.logText("[LightCtrl] total globe lights = "+ totalLights, true);
        
        
        
    }

    #endregion initialization
}
