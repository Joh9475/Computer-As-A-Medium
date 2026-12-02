using TMPro;
using UnityEngine;
using System.Collections;

public class NPC3Dialogue : MonoBehaviour
{
    public TextMeshProUGUI dialogueText;

    public string[] dialogues =
    {
        "Hello, Player!",
        "You have 4 more days to get the pirate token!",
    };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dialogueText.text = "";
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(ShowDialogue());
        }
    }
    IEnumerator ShowDialogue()
    {
        for (int i = 0; i < dialogues.Length; i++)
        {
            dialogueText.text = dialogues[i];
            //dialogueText.text = dialogues[0];
            //dialogueText.text = "Hello, Player!";

            //second time
            //dialogueText.text = dialogues[1];
            //dialogueText.text = "Use wasd to move!";

            yield return new WaitForSeconds(3f);
        }

        dialogueText.text = "";
    }
}
