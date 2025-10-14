using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    public TextMeshProUGUI answerText;

    private List <string> negAnswer = new List<string>
        { "You can think I'm wrong, but that's no reason to quit thinking",
        "No neurologist in his right mind would recommend that",
        "God, you are such an idiot",
        "We all make mistakes",
        "Ask Cuddy",
        "Well it isn't lupus",
        "Get a prescription",
        "Huh.",
        "This vexes me",
        "Try killing a man with your thumb",
        "Do I get bonus points if I act like I care?",
        "Everyone lies",
    };

    private List <string> posAnswer = new List<string>
        { "yur",
          "yea whatever",
          "sure"
    };
    
    [Range(0f, 100f)]
    public float optimismPerc = 50f;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            float prob = optimismPerc / 100f;

            List<string> selectedList;
            if (Random.value < prob)
            {
                selectedList = posAnswer;
            }
            else
            {
                selectedList = negAnswer;
            }

            int randomIndex = Random.Range(0, selectedList.Count);
            string answer = selectedList[randomIndex];
            answerText.text = answer;
        }
    }
}
