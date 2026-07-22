using System.Collections.Generic;
using System;
using UnityEngine;

public class ShowHitboxesScript : MonoBehaviour
{
    public float sorryForStealingYourHitboxFunctionalityDueToLag = Mathf.PI;

    private Material lineMat;

    private void EnsureMat()
	{
		if (!(lineMat != null))
		{
			Shader shader = Shader.Find("Hidden/Internal-Colored");
			if (!(shader == null))
			{
				lineMat = new Material(shader);
				lineMat.hideFlags = HideFlags.HideAndDontSave;
				lineMat.SetInt("_ZWrite", 0);
				lineMat.SetInt("_ZTest", 8);
			}
		}
	}

    private void OnRenderObject()
	{
		if (!MegahackManager.showHitboxes)
		{
			return;
		}
		//bool flag = CheatManager.ShowHitboxTrail && CheatManager.HitboxTrail.Count > 0;
		//bool flag2 = CheatManager.ShowHitboxOnDeath && CheatManager.DeathHitboxCorners != null;
		if (!MegahackManager.showHitboxes)
		{
			return;
		}
		EnsureMat();
		if (lineMat == null)
		{
			return;
		}
		lineMat.SetPass(0);
		GL.PushMatrix();
		GL.Begin(1);
		if (MegahackManager.showHitboxes)
		{
			DrawTag("Hazard", new Color(1f, 0f, 0f, 1f));
			DrawTag("Wall", new Color(0f, 0f, 1f, 1f));
            DrawTag("Orb", new Color(0f, 1f, 0f, 1f));
            DrawTag("Pad", new Color(0f, 1f, 0f, 1f));
            DrawTag("Portal", new Color(0f, 1f, 0f, 1f));
			DrawSlopes();
			PlayerScript playerScript = UnityEngine.Object.FindObjectOfType<PlayerScript>();
			if (playerScript != null && playerScript.CubeCollider != null && playerScript.CubeCollider.enabled)
			{
				DrawCollider(playerScript.CubeCollider, new Color(0f, 0f, 1f, 1f));
			}
		}
		GL.End();
		GL.PopMatrix();
	}

	private void DrawCornerBox(Vector3[] p, Color c)
	{
		if (p != null && p.Length >= 8)
		{
			GL.Color(c);
			int[,] array = new int[12, 2]
			{
				{ 0, 1 },
				{ 0, 2 },
				{ 0, 4 },
				{ 1, 3 },
				{ 1, 5 },
				{ 2, 3 },
				{ 2, 6 },
				{ 3, 7 },
				{ 4, 5 },
				{ 4, 6 },
				{ 5, 7 },
				{ 6, 7 }
			};
			for (int i = 0; i < 12; i++)
			{
				GL.Vertex(p[array[i, 0]]);
				GL.Vertex(p[array[i, 1]]);
			}
		}
	}

	private void DrawSlopes()
	{
		MeshCollider[] array = UnityEngine.Object.FindObjectsOfType<MeshCollider>();
		for (int i = 0; i < array.Length; i++)
		{
			if (!(array[i] == null) && array[i].enabled && array[i].name.IndexOf("Slope", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				Color c = array[i].CompareTag("Hazard") ? new Color(1f, 0f, 0f, 1f) : new Color(0f, 0f, 1f, 1f);
				DrawCollider(array[i], c);
			}
		}
	}

	private void DrawTag(string tag, Color c)
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag(tag);
		for (int i = 0; i < array.Length; i++)
		{
			Collider component = array[i].GetComponent<Collider>();
			if (component != null && component.enabled)
			{
				DrawCollider(component, c);
			}
		}
	}

	private void DrawCollider(Collider col, Color c)
	{
		GL.Color(c);
		if (col is BoxCollider { transform: var transform, center: var center } boxCollider)
		{
			Vector3 vector = boxCollider.size * 0.5f;
			Vector3[] array = new Vector3[8];
			int num = 0;
			for (int i = -1; i <= 1; i += 2)
			{
				for (int j = -1; j <= 1; j += 2)
				{
					for (int k = -1; k <= 1; k += 2)
					{
						array[num++] = transform.TransformPoint(center + new Vector3(vector.x * (float)i, vector.y * (float)j, vector.z * (float)k));
					}
				}
			}
			int[,] array2 = new int[12, 2]
			{
				{ 0, 1 },
				{ 0, 2 },
				{ 0, 4 },
				{ 1, 3 },
				{ 1, 5 },
				{ 2, 3 },
				{ 2, 6 },
				{ 3, 7 },
				{ 4, 5 },
				{ 4, 6 },
				{ 5, 7 },
				{ 6, 7 }
			};
			for (int l = 0; l < 12; l++)
			{
				GL.Vertex(array[array2[l, 0]]);
				GL.Vertex(array[array2[l, 1]]);
			}
		}
		else if (col is MeshCollider meshCollider && meshCollider.sharedMesh != null)
		{
			if (meshCollider.sharedMesh.isReadable)
			{
				DrawMesh(meshCollider.sharedMesh, meshCollider.transform, c);
			}
			else
			{
				DrawLocalBounds(meshCollider.sharedMesh.bounds, meshCollider.transform, c);
			}
		}
		else if (col is SphereCollider { transform: var transform2 } sphereCollider)
		{
			Vector3 p = transform2.TransformPoint(sphereCollider.center);
			Vector3 lossyScale = transform2.lossyScale;
			float r = sphereCollider.radius * Mathf.Max(Mathf.Abs(lossyScale.x), Mathf.Abs(lossyScale.y), Mathf.Abs(lossyScale.z));
			DrawCircle(p, Vector3.right, Vector3.up, r, c);
			DrawCircle(p, Vector3.right, Vector3.forward, r, c);
			DrawCircle(p, Vector3.up, Vector3.forward, r, c);
		}
		else if (col is CapsuleCollider cap)
		{
			DrawCapsule(cap, c);
		}
		else
		{
			DrawBounds(col.bounds, c);
		}
	}

	private void DrawMesh(Mesh m, Transform t, Color c)
	{
		GL.Color(c);
		Vector3[] vertices = m.vertices;
		int[] triangles = m.triangles;
		for (int i = 0; i + 2 < triangles.Length; i += 3)
		{
			Vector3 v = t.TransformPoint(vertices[triangles[i]]);
			Vector3 v2 = t.TransformPoint(vertices[triangles[i + 1]]);
			Vector3 v3 = t.TransformPoint(vertices[triangles[i + 2]]);
			GL.Vertex(v);
			GL.Vertex(v2);
			GL.Vertex(v2);
			GL.Vertex(v3);
			GL.Vertex(v3);
			GL.Vertex(v);
		}
	}

	private void DrawCircle(Vector3 p, Vector3 a, Vector3 b, float r, Color c)
	{
		GL.Color(c);
		int num = 28;
		Vector3 v = p + a * r;
		for (int i = 1; i <= num; i++)
		{
			float f = (float)i / (float)num * MathF.PI * 2f;
			Vector3 vector = p + (a * Mathf.Cos(f) + b * Mathf.Sin(f)) * r;
			GL.Vertex(v);
			GL.Vertex(vector);
			v = vector;
		}
	}

	private void DrawCapsule(CapsuleCollider cap, Color c)
	{
		Transform transform = cap.transform;
		Vector3 lossyScale = transform.lossyScale;
		Vector3 direction = ((cap.direction == 0) ? Vector3.right : ((cap.direction == 1) ? Vector3.up : Vector3.forward));
		float num;
		float num2;
		if (cap.direction == 0)
		{
			num = Mathf.Max(Mathf.Abs(lossyScale.y), Mathf.Abs(lossyScale.z));
			num2 = Mathf.Abs(lossyScale.x);
		}
		else if (cap.direction == 1)
		{
			num = Mathf.Max(Mathf.Abs(lossyScale.x), Mathf.Abs(lossyScale.z));
			num2 = Mathf.Abs(lossyScale.y);
		}
		else
		{
			num = Mathf.Max(Mathf.Abs(lossyScale.x), Mathf.Abs(lossyScale.y));
			num2 = Mathf.Abs(lossyScale.z);
		}
		float num3 = cap.radius * num;
		float num4 = Mathf.Max(cap.height * num2, num3 * 2f);
		float num5 = num4 * 0.5f - num3;
		Vector3 vector = transform.TransformPoint(cap.center);
		Vector3 normalized = transform.TransformDirection(direction).normalized;
		Vector3 vector2 = Vector3.Cross(normalized, Vector3.forward);
		if (vector2.sqrMagnitude < 0.0001f)
		{
			vector2 = Vector3.Cross(normalized, Vector3.up);
		}
		vector2.Normalize();
		Vector3 normalized2 = Vector3.Cross(normalized, vector2).normalized;
		Vector3 vector3 = vector + normalized * num5;
		Vector3 vector4 = vector - normalized * num5;
		DrawCircle(vector3, vector2, normalized2, num3, c);
		DrawCircle(vector4, vector2, normalized2, num3, c);
		DrawCircle(vector3, vector2, normalized, num3, c);
		DrawCircle(vector3, normalized2, normalized, num3, c);
		DrawCircle(vector4, vector2, normalized, num3, c);
		DrawCircle(vector4, normalized2, normalized, num3, c);
		GL.Color(c);
		GL.Vertex(vector3 + vector2 * num3);
		GL.Vertex(vector4 + vector2 * num3);
		GL.Vertex(vector3 - vector2 * num3);
		GL.Vertex(vector4 - vector2 * num3);
		GL.Vertex(vector3 + normalized2 * num3);
		GL.Vertex(vector4 + normalized2 * num3);
		GL.Vertex(vector3 - normalized2 * num3);
		GL.Vertex(vector4 - normalized2 * num3);
	}

	private void DrawLocalBounds(Bounds local, Transform t, Color c)
	{
		Vector3 center = local.center;
		Vector3 extents = local.extents;
		Vector3[] array = new Vector3[8];
		int num = 0;
		for (int i = -1; i <= 1; i += 2)
		{
			for (int j = -1; j <= 1; j += 2)
			{
				for (int k = -1; k <= 1; k += 2)
				{
					array[num++] = t.TransformPoint(center + new Vector3(extents.x * (float)i, extents.y * (float)j, extents.z * (float)k));
				}
			}
		}
		int[,] array2 = new int[12, 2]
		{
			{ 0, 1 },
			{ 0, 2 },
			{ 0, 4 },
			{ 1, 3 },
			{ 1, 5 },
			{ 2, 3 },
			{ 2, 6 },
			{ 3, 7 },
			{ 4, 5 },
			{ 4, 6 },
			{ 5, 7 },
			{ 6, 7 }
		};
		GL.Color(c);
		for (int l = 0; l < 12; l++)
		{
			GL.Vertex(array[array2[l, 0]]);
			GL.Vertex(array[array2[l, 1]]);
		}
	}

	private void DrawBounds(Bounds b, Color c)
	{
		Vector3 min = b.min;
		Vector3 max = b.max;
		Vector3[] array = new Vector3[8]
		{
			new Vector3(min.x, min.y, min.z),
			new Vector3(max.x, min.y, min.z),
			new Vector3(max.x, min.y, max.z),
			new Vector3(min.x, min.y, max.z),
			new Vector3(min.x, max.y, min.z),
			new Vector3(max.x, max.y, min.z),
			new Vector3(max.x, max.y, max.z),
			new Vector3(min.x, max.y, max.z)
		};
		int[,] array2 = new int[12, 2]
		{
			{ 0, 1 },
			{ 1, 2 },
			{ 2, 3 },
			{ 3, 0 },
			{ 4, 5 },
			{ 5, 6 },
			{ 6, 7 },
			{ 7, 4 },
			{ 0, 4 },
			{ 1, 5 },
			{ 2, 6 },
			{ 3, 7 }
		};
		GL.Color(c);
		for (int i = 0; i < 12; i++)
		{
			GL.Vertex(array[array2[i, 0]]);
			GL.Vertex(array[array2[i, 1]]);
		}
	}
}