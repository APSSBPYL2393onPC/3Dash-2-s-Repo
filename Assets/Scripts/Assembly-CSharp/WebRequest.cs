using System.Collections;
using System.Text;
using UnityEngine.Networking;

public static class WebRequest
{
	private static readonly string AUTH_URL = "http://delugedrip.com:30924/3Dash/login";

	private static readonly string VERSION = "1.2.1";

	private static string token = "n";

	public static UnityWebRequest Post(string uri, string data)
	{
		return new UnityWebRequest(uri)
		{
			uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(data)),
			downloadHandler = new DownloadHandlerBuffer(),
			method = "POST"
		};
	}

	public static void Authenticate(UnityWebRequest request)
	{
		request.SetRequestHeader("Authorization", token);
	}

	public static void ApplyVersion(UnityWebRequest request)
	{
		request.SetRequestHeader("Version", VERSION);
	}

	public static IEnumerator AuthenticationRoutine()
	{
		using UnityWebRequest req = UnityWebRequest.Post(AUTH_URL, "bean");
		ApplyVersion(req);
		yield return req.SendWebRequest();
		if (req.result == UnityWebRequest.Result.Success)
		{
			token = req.downloadHandler.text;
		}
	}
}
