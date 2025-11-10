using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class coincollector : MonoBehaviour
{
    public AudioSource collectionsound;
    // Start is called before the first frame update
    private int coinsCollected;
    [SerializeField] private TextMeshProUGUI scoreText;
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "coins")
        {
            if (collectionsound != null)
                collectionsound.Play();
            coinsCollected++;
            Destroy(other.gameObject);
            scoreText.text = coinsCollected.ToString();

        }
    }
}

