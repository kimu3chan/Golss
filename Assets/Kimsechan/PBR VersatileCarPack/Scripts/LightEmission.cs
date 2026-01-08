using UnityEngine;
using System.Collections;

public class LightEmission : MonoBehaviour
{
	public float emissiveIntensity = 0;

	Material material;

	void Start ()
	{
		material = GetComponent<Renderer>().sharedMaterial;
		material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
	}
	

	void Update ()
	{
		material.SetColor ("_EmissionColor", Color.white * emissiveIntensity);
	}
}
