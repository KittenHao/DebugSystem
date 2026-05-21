using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Test : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.J))
        {
            Debug.Log("J");
        }
    }
    private string textFieldString = "阿爸阿爸";
    private void OnGUI()
    {
        GUI.Box(new Rect(10, 10, 100, 90), "看这里！");

        if (GUI.Button(new Rect(20, 40, 80, 20), "点这里！"))
        {
            Debug.Log("OK");
        }
        if (GUI.RepeatButton(new Rect(120, 25, 100, 30), "RepeatButton"))
        {
            Debug.Log("Repeat");
        }
        textFieldString = GUI.TextField(new Rect(25, 25, 100, 30), textFieldString);
        Debug.LogError(textFieldString);
    }
}
