using System.Collections.Generic;
using UnityEngine;

public class Table : MonoBehaviour
{
    public List<GameObject> primaries = new List<GameObject>();
    public Transform[] primariesT;
    public List<GameObject> secondary = new List<GameObject>();
    public Transform[] secondaryT;
    public List<GameObject> healings = new List<GameObject>();
    public Transform[] healingsT;
    void Start()
    {
        AssignTable(2, "Primary");
        AssignTable(1, "Secondary");
        AssignTable(1, "Healings");
    }

    public void AssignTable(int count, string type)
    {
        for (int i = 0; i < count; i++)
        {
            int randomInt = 0;
            if (type == "Primary")
            {
                randomInt = Random.Range(0, primaries.Count);
                primaries[randomInt].SetActive(true);
                primaries[randomInt].transform.position = primariesT[i].position;
                primaries[randomInt].transform.rotation = primariesT[i].rotation;
                primaries.Remove(primaries[randomInt]);
            }
            else if (type == "Secondary")
            {
                randomInt = Random.Range(0, secondary.Count);
                secondary[randomInt].SetActive(true);
                secondary[randomInt].transform.position = secondaryT[i].position;
                secondary[randomInt].transform.rotation = secondaryT[i].rotation;
                secondary.Remove(secondary[randomInt]);
            }
            else if (type == "Healings")
            {
                randomInt = Random.Range(0, healings.Count);
                healings[randomInt].SetActive(true);
                healings[randomInt].transform.position = healingsT[i].position;
                healings[randomInt].transform.rotation = healingsT[i].rotation;
                healings.Remove(healings[randomInt]);
            }
        }
    }
}
