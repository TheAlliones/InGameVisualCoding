using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Connector : MonoBehaviour
{
    public GameObject s_connector_Prefab;
    
    public Connector_Handle addConnector()
    {
        return Instantiate(s_connector_Prefab, transform).GetComponent<Connector_Handle>();
    }
}
