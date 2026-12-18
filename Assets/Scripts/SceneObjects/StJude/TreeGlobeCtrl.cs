using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TreeGlobeCtrl : MonoBehaviour
{
    private AAMVC.Unity.ApplicationControl appControl;

    private bool initComplete = false;
    
    private static int maxNumberOfGlobeStringsPerTree = 6;
    [Header("Globe Lights:")]

    public int actualNumberOfGlobeStrings0 = 0;
    public GameObject[] tree0GlobeStrings= new GameObject[maxNumberOfGlobeStringsPerTree];
    public int actualNumberOfGlobeStrings1= 0;
    public GameObject[] tree1GlobeStrings= new GameObject[maxNumberOfGlobeStringsPerTree];
    public int actualNumberOfGlobeStrings2 = 0;
    public GameObject[] tree2GlobeStrings= new GameObject[maxNumberOfGlobeStringsPerTree];
    
    [Header("Relays and Spot Lights:")]

    public GameObject relayGlobeString;
    public GameObject spotlightGlobeString;
    
    
    private static int maxNumberOfGlobeLights = 250;
    private int actualNumberOfGlobeLights = 0;
    private GameObject[] lights = new GameObject[maxNumberOfGlobeLights];
    private Z_InidivdualLightCtrl[] lightCtrl = new Z_InidivdualLightCtrl[maxNumberOfGlobeLights];

    private int numberOfDMXChannelsPerLight = 3;
    
    // ambient sparkles
    [Header("Ambient Sparkle Settings:")] 
    private bool ambientSparkleAnimationIsActive = false;
    private int ambientSparkleCounter = 0;
    private bool doRunAmbientSparkleFast = true;
    
    [Header("Animation variables:")]

    public int ambientSparkleFrequency = 8;
    public int numberOfAmbientSparklesPerPass = 3;
    public int sparkleRampUp = 8;
    public int sparkleHold = 20;

    // wave sparkles
    public GameObject globeWaveCenterPoint;
    private float sparkleRadius;
    private bool sparkleWaveIsActive = false;
    public float sparkleWaveSpeed = 0.1f;
    
    
    // Spot Lights
    private float spotLightIntensityAmbient = 0.5f;
    private float spotLightIntensityActive = 1.0f;
    
    private void Awake()
    {
        appControl = AAMVC.Unity.ApplicationControl.Instance;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!initComplete)
            return;
        
        
        if (ambientSparkleAnimationIsActive)
        {
            updateAmbientSparkles();
        }

        if (sparkleWaveIsActive)
        {
            updateSparkleWave();
        }
    }

    //private Vector3 spotLightIntensityAmbient = new Vector3(0.7f, 0.7f, 0);
    //private Vector3 spotLightIntensityActive = new Vector3(0.95f, 0.95f, 0);
    
    public void fadeOutAllLights()
    {
        Vector3 lightOff = new Vector3(0, 0, 0);
        Vector3 lightOn = new Vector3(1, 1, 1);
        //ambientSparkleAnimationIsActive = false;
        
        for (int i = 0; i < actualNumberOfGlobeLights; ++i)
        {
            if (i == actualNumberOfGlobeLights - 1) // these are the spot lights - default is ambient
            {
                //lightCtrl[i].animatColorValueTo(new Vector3(spotLightIntensityAmbient, spotLightIntensityAmbient, 0.0f), 10);
                //lightCtrl[i].adjustGlobeDefaultColorTo(new Vector3(spotLightIntensityAmbient, spotLightIntensityAmbient, 0.0f)); // in case some are still sparkling
                lightCtrl[i].animatColorValueTo(lightOff, 10);
                lightCtrl[i].adjustGlobeDefaultColorTo(lightOff); // in case some are still sparkling
            }
            else if ((i == actualNumberOfGlobeLights - 2) || (i == actualNumberOfGlobeLights - 3)|| (i == actualNumberOfGlobeLights - 4)) // these are the relays - must always be ON
            {
                lightCtrl[i].animatColorValueTo(lightOn, 10);
                lightCtrl[i].adjustGlobeDefaultColorTo(lightOn); // in case some are still sparkling
            }
            else
            {
                lightCtrl[i].animatColorValueTo(lightOff, 10);
                lightCtrl[i].adjustGlobeDefaultColorTo(lightOff); // in case some are still sparkling
            }

        }
    }

    public void turnOffSpotLights()
    {
        Vector3 lightOff = new Vector3(0, 0, 0);
        Vector3 lightOn = new Vector3(1, 1, 1);

        int whichLight = actualNumberOfGlobeLights - 1;
        
        lightCtrl[whichLight].animatColorValueTo(lightOff, 10);
        lightCtrl[whichLight].adjustGlobeDefaultColorTo(lightOff); // in case some are still sparkling

    }

    public void fadeInAllLights()
    {
        Vector3 lightOn = new Vector3(1, 1, 1);

        for (int i = 0; i < actualNumberOfGlobeLights; ++i)
        {
            if (i == actualNumberOfGlobeLights - 1) // these are the spot lights - default is ambient
            {
                lightCtrl[i].animatColorValueTo(new Vector3(spotLightIntensityAmbient, spotLightIntensityAmbient, 0.0f), 10);
            }
            else
                lightCtrl[i].animatColorValueTo(lightOn, 10);
        }
    }

    public void updateColorsTo(int whichTreeIndex, Color whichColor0)
    {
        
        Vector3 newColor = new Vector3(whichColor0.r, whichColor0.g, whichColor0.b); // converts from color to vector3
        
        for (int i = 0; i < actualNumberOfGlobeLights; ++i)
        {
            if (lightCtrl[i].treeId == whichTreeIndex)
                lightCtrl[i].adjustGlobeDefaultColorTo(newColor);
        }
    }
    
    public void startAmbientSparkles()
    {
        ambientSparkleCounter = 0;
        ambientSparkleAnimationIsActive = true;
        doRunAmbientSparkleFast = true;
        ambientSparkleFrequency = 8; // default
        numberOfAmbientSparklesPerPass = 3; // default
        sparkleRampUp = 8; // default
        sparkleHold = 20; // default
    }

    public void startAmbientSparklesSlow()
    {
        ambientSparkleCounter = 0;
        ambientSparkleAnimationIsActive = true;
        doRunAmbientSparkleFast = false;
        // slower settings:
        ambientSparkleFrequency = 16; // default
        numberOfAmbientSparklesPerPass = 2; // default
        sparkleRampUp = 12; // default
        sparkleHold = 40; // default
    }

    public void stopAmbientSparkles()
    {
        ambientSparkleAnimationIsActive = false;
    }

    public void startSparkleWave()
    {
        sparkleRadius = 0;
        resetAllLightSparkleWaves();
        sparkleWaveIsActive = true;
    }

    
    private void updateAmbientSparkles()
    {
        ambientSparkleCounter += 1;
        int pickRandomLight = -1;
        int i;
        
        if (ambientSparkleCounter >= ambientSparkleFrequency)
        {
            ambientSparkleCounter = 0;
            // select n random lights and instruct them to sparkle
            for (i = 0; i < numberOfAmbientSparklesPerPass; ++i)
            {
                pickRandomLight = UnityEngine.Random.Range(0, actualNumberOfGlobeLights-2); // subtract 2 for relays and spot lights
                lightCtrl[pickRandomLight].startAmbientGlobeSparkle(sparkleRampUp, sparkleHold);
            }
        }
    }

    private void resetAllLightSparkleWaves()
    {
        for (int i = 0; i < actualNumberOfGlobeLights-1; ++i)
        {

            lightCtrl[i].sparkleWaveAlreadyHit = false;
           
        }
    }
    
    private void updateSparkleWave()
    {
        sparkleRadius += sparkleWaveSpeed;
        int randomRampUp;
        int randomDelay;
        int randomHold;
        
        for (int i = 0; i < actualNumberOfGlobeLights-1; ++i)
        {
            if (lightCtrl[i].globeRangeFromWall < sparkleRadius)
            {
                if (!lightCtrl[i].sparkleWaveAlreadyHit)
                {
                    randomRampUp = UnityEngine.Random.Range(8, 12);
                    randomHold = UnityEngine.Random.Range(10, 20);
                    randomDelay = UnityEngine.Random.Range(0, 10);
                    lightCtrl[i].startAmbientGlobeSparkle(randomRampUp, randomHold+randomDelay, randomDelay);
                    lightCtrl[i].sparkleWaveAlreadyHit = true;
                }
            }
        }

        if (sparkleRadius > 20)
            sparkleWaveIsActive = false;
    }
    
    
    public void checkForColorChanges()
    {
        for (int i = 0; i < actualNumberOfGlobeLights; ++i)
        {
            byte newValue = 0;
            if (lightCtrl[i].isDirty())
            {
                lightCtrl[i].updateFeedback();
                //float retrieveBrightnessFromLight = lightCtrl[i].highlightBrightness;
                
                // retreive R, G, B
                newValue = (byte)Math.Floor(lightCtrl[i].currentColor.x * 255); // artnet values are between 0-255
                appControl.updateIndividualArtNetValue(lightCtrl[i].DMXUniverse,lightCtrl[i].DMXStartChannel, newValue);
                newValue = (byte)Math.Floor(lightCtrl[i].currentColor.y * 255);
                appControl.updateIndividualArtNetValue(lightCtrl[i].DMXUniverse,lightCtrl[i].DMXStartChannel + 1, newValue);
                newValue = (byte)Math.Floor(lightCtrl[i].currentColor.z * 255);
                appControl.updateIndividualArtNetValue(lightCtrl[i].DMXUniverse,lightCtrl[i].DMXStartChannel + 2, newValue);

                // retreive W
                //newValue = (byte)Math.Floor((lightCtrl[i].highlightBrightness / 100f) * 255);
                //appControl.updateIndividualArtNetValue(lightCtrl[i].DMXUniverse, lightCtrl[i].DMXStartChannel + 4, newValue);
            }
        }
    }

    public void adjustFarSensingStatus(bool whichStatusLeft, bool whichStatusRight)
    {
        Vector3 spotLightBrightness = new Vector3(spotLightIntensityAmbient, spotLightIntensityAmbient, 0f);
        if (whichStatusLeft)
        {
            spotLightBrightness.y = spotLightIntensityActive;
        }

        if (whichStatusRight)
        {
            spotLightBrightness.x = spotLightIntensityActive;
        }
        
        lightCtrl[actualNumberOfGlobeLights-1].animatColorValueTo(spotLightBrightness, 90);
        
    }
    
    #region initialize

    public int organizeAttachedLights()
    {
        int valueToReturn = 0;
        //int numberOfGlobeLightsInTree = 0;
        int numberOfGlobeLightsInLightString = 0;
        int i, j;
        // collect all children of this GO (should all be lights)
        int runningDMXChannelCounter = 0;
        int whichDMXUniverse;

        int runningLightControllerCounter = 0;
        float rangeFromWallTarget;


        for (i = 0; i < actualNumberOfGlobeStrings0; ++i)
        {
            List<GameObject> genericLightPart0 = new List<GameObject>();
            Transform parent_LightString = tree0GlobeStrings[i].transform;
            TreePartOrg treePartOrg0 = tree0GlobeStrings[i].GetComponent<TreePartOrg>();

            foreach (Transform child_t in parent_LightString)
            {
                if (child_t != null)
                    genericLightPart0.Add(child_t.gameObject);
            }

            numberOfGlobeLightsInLightString = genericLightPart0.Count;
            actualNumberOfGlobeLights += numberOfGlobeLightsInLightString;
            runningDMXChannelCounter = treePartOrg0.treePartDMXStartChannel - 1;
            whichDMXUniverse = treePartOrg0.treePartUniverse - 1;
            for (j = 0; j < numberOfGlobeLightsInLightString; ++j)
            {
                lights[runningLightControllerCounter] = genericLightPart0[j];
                lightCtrl[runningLightControllerCounter] = lights[runningLightControllerCounter].GetComponent<Z_InidivdualLightCtrl>();
                if (lightCtrl[runningLightControllerCounter].isGlobe)
                {
                    lightCtrl[runningLightControllerCounter].treeId = 0;
                    lights[runningLightControllerCounter].name = "T0_gb_lt_" + j;
                    lightCtrl[runningLightControllerCounter].DMXUniverse = whichDMXUniverse;
                    lightCtrl[runningLightControllerCounter].screenPosition = lights[runningLightControllerCounter].transform.position;
                    rangeFromWallTarget = Vector3.Distance(lights[runningLightControllerCounter].transform.position, globeWaveCenterPoint.transform.position);
                    lightCtrl[runningLightControllerCounter].globeRangeFromWall = rangeFromWallTarget;
                    lightCtrl[runningLightControllerCounter].DMXStartChannel = runningDMXChannelCounter;

                    runningLightControllerCounter += 1;
                    runningDMXChannelCounter += numberOfDMXChannelsPerLight;
                }
            }
        }


        for (i = 0; i < actualNumberOfGlobeStrings1; ++i)
        {
            List<GameObject> genericLightPart1 = new List<GameObject>();
            Transform parent_LightString = tree1GlobeStrings[i].transform;
            TreePartOrg treePartOrg1 = tree1GlobeStrings[i].GetComponent<TreePartOrg>();

            foreach (Transform child_t in parent_LightString)
            {
                if (child_t != null)
                    genericLightPart1.Add(child_t.gameObject);
            }

            numberOfGlobeLightsInLightString = genericLightPart1.Count;
            actualNumberOfGlobeLights += numberOfGlobeLightsInLightString;
            runningDMXChannelCounter = treePartOrg1.treePartDMXStartChannel - 1;
            whichDMXUniverse = treePartOrg1.treePartUniverse - 1;

            for (j = 0; j < numberOfGlobeLightsInLightString; ++j)
            {
                lights[runningLightControllerCounter] = genericLightPart1[j];
                lightCtrl[runningLightControllerCounter] = lights[runningLightControllerCounter].GetComponent<Z_InidivdualLightCtrl>();
                if (lightCtrl[runningLightControllerCounter].isGlobe)
                {
                    lightCtrl[runningLightControllerCounter].treeId = 1;
                    lights[runningLightControllerCounter].name = "T1_gb_lt_" + j;
                    lightCtrl[runningLightControllerCounter].DMXUniverse = whichDMXUniverse;
                    lightCtrl[runningLightControllerCounter].screenPosition = lights[runningLightControllerCounter].transform.position;
                    rangeFromWallTarget = Vector3.Distance(lights[runningLightControllerCounter].transform.position, globeWaveCenterPoint.transform.position);
                    lightCtrl[runningLightControllerCounter].globeRangeFromWall = rangeFromWallTarget;
                    lightCtrl[runningLightControllerCounter].DMXStartChannel = runningDMXChannelCounter;

                    runningLightControllerCounter += 1;
                    runningDMXChannelCounter += numberOfDMXChannelsPerLight;
                }
            }
        }


        for (i = 0; i < actualNumberOfGlobeStrings2; ++i)
        {
            List<GameObject> genericLightPart2 = new List<GameObject>();
            Transform parent_LightString = tree2GlobeStrings[i].transform;
            TreePartOrg treePartOrg2 = tree2GlobeStrings[i].GetComponent<TreePartOrg>();

            foreach (Transform child_t in parent_LightString)
            {
                if (child_t != null)
                    genericLightPart2.Add(child_t.gameObject);
            }

            numberOfGlobeLightsInLightString = genericLightPart2.Count;
            actualNumberOfGlobeLights += numberOfGlobeLightsInLightString;
            runningDMXChannelCounter = treePartOrg2.treePartDMXStartChannel - 1;
            whichDMXUniverse = treePartOrg2.treePartUniverse - 1;

            for (j = 0; j < numberOfGlobeLightsInLightString; ++j)
            {
                lights[runningLightControllerCounter] = genericLightPart2[j];
                lightCtrl[runningLightControllerCounter] = lights[runningLightControllerCounter].GetComponent<Z_InidivdualLightCtrl>();
                if (lightCtrl[runningLightControllerCounter].isGlobe)
                {
                    lightCtrl[runningLightControllerCounter].treeId = 2;
                    lights[runningLightControllerCounter].name = "T2_gb_lt_" + j;
                    lightCtrl[runningLightControllerCounter].DMXUniverse = whichDMXUniverse;
                    lightCtrl[runningLightControllerCounter].screenPosition = lights[runningLightControllerCounter].transform.position;
                    rangeFromWallTarget = Vector3.Distance(lights[runningLightControllerCounter].transform.position, globeWaveCenterPoint.transform.position);
                    lightCtrl[runningLightControllerCounter].globeRangeFromWall = rangeFromWallTarget;
                    lightCtrl[runningLightControllerCounter].DMXStartChannel = runningDMXChannelCounter;

                    runningLightControllerCounter += 1;
                    runningDMXChannelCounter += numberOfDMXChannelsPerLight;
                }
            }
        }

        List<GameObject> genericRelayLightPart = new List<GameObject>();
        Transform parent_LightString3 = relayGlobeString.transform;
        TreePartOrg relayPartOrg = relayGlobeString.GetComponent<TreePartOrg>();

        foreach (Transform child_t in parent_LightString3)
        {
            if (child_t != null)
                genericRelayLightPart.Add(child_t.gameObject);
        }

        numberOfGlobeLightsInLightString = genericRelayLightPart.Count;
        actualNumberOfGlobeLights += numberOfGlobeLightsInLightString;
        runningDMXChannelCounter = relayPartOrg.treePartDMXStartChannel - 1;
        whichDMXUniverse = relayPartOrg.treePartUniverse - 1;

        for (j = 0; j < numberOfGlobeLightsInLightString; ++j)
        {
            lights[runningLightControllerCounter] = genericRelayLightPart[j];
            lightCtrl[runningLightControllerCounter] = lights[runningLightControllerCounter].GetComponent<Z_InidivdualLightCtrl>();
            if (lightCtrl[runningLightControllerCounter].isGlobe)
            {
                lightCtrl[runningLightControllerCounter].treeId = 3;
                lights[runningLightControllerCounter].name = "T3_gb_lt_" + j;
                lightCtrl[runningLightControllerCounter].DMXUniverse = whichDMXUniverse;
                lightCtrl[runningLightControllerCounter].screenPosition = lights[runningLightControllerCounter].transform.position;
                rangeFromWallTarget = Vector3.Distance(lights[runningLightControllerCounter].transform.position, globeWaveCenterPoint.transform.position);
                lightCtrl[runningLightControllerCounter].globeRangeFromWall = rangeFromWallTarget;
                lightCtrl[runningLightControllerCounter].DMXStartChannel = runningDMXChannelCounter;

                runningLightControllerCounter += 1;
                runningDMXChannelCounter += numberOfDMXChannelsPerLight;
            }
        }
        
        
        List<GameObject> genericSpotLightPart = new List<GameObject>();
        Transform parent_LightString4 = spotlightGlobeString.transform;
        TreePartOrg spotlightPartOrg = spotlightGlobeString.GetComponent<TreePartOrg>();

        foreach (Transform child_t in parent_LightString4)
        {
            if (child_t != null)
                genericSpotLightPart.Add(child_t.gameObject);
        }

        numberOfGlobeLightsInLightString = genericSpotLightPart.Count;
        actualNumberOfGlobeLights += numberOfGlobeLightsInLightString;
        runningDMXChannelCounter = spotlightPartOrg.treePartDMXStartChannel - 1;
        whichDMXUniverse = spotlightPartOrg.treePartUniverse - 1;

        for (j = 0; j < numberOfGlobeLightsInLightString; ++j)
        {
            lights[runningLightControllerCounter] = genericSpotLightPart[j];
            lightCtrl[runningLightControllerCounter] = lights[runningLightControllerCounter].GetComponent<Z_InidivdualLightCtrl>();
            if (lightCtrl[runningLightControllerCounter].isGlobe)
            {
                lightCtrl[runningLightControllerCounter].treeId = 4;
                lights[runningLightControllerCounter].name = "T4_gb_lt_" + j;
                lightCtrl[runningLightControllerCounter].DMXUniverse = whichDMXUniverse;
                lightCtrl[runningLightControllerCounter].screenPosition = lights[runningLightControllerCounter].transform.position;
                rangeFromWallTarget = Vector3.Distance(lights[runningLightControllerCounter].transform.position, globeWaveCenterPoint.transform.position);
                lightCtrl[runningLightControllerCounter].globeRangeFromWall = rangeFromWallTarget;
                lightCtrl[runningLightControllerCounter].DMXStartChannel = runningDMXChannelCounter;

                runningLightControllerCounter += 1;
                runningDMXChannelCounter += numberOfDMXChannelsPerLight;
            }
        }


        appControl.logText("[TREEGLOBECTRL] Globes organized successfully. qty: " + actualNumberOfGlobeLights);
        initComplete = true;
        fadeOutAllLights();
        globeWaveCenterPoint.SetActive(false);
        return actualNumberOfGlobeLights;

    }

    #endregion initialize
}
