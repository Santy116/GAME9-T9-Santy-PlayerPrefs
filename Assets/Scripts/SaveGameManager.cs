using UnityEngine;

public class SaveGameManager : MonoBehaviour
{
    [Header("Player")]
    public Transform player;

    [Header("Load Setting")]
    public bool loadOnStart = true;

    private const string PlayerXKey = "Player_X";
    private const string PlayerYKey = "Player_Y";
    private const string PlayerZKey = "Player_Z";
    private const string HasSavedGameKey = "Has_Saved_Game";

    private void Start()
    {
        if (loadOnStart)
        {
            LoadPlayerPosition();
        }
    }

    public void SavePlayerPosition()
    {
        if (player == null)
        {
            Debug.LogWarning("Player belum dihubungkan ke SaveGameManager.");
            return;
        }

        PlayerPrefs.SetFloat(PlayerXKey, player.position.x);
        PlayerPrefs.SetFloat(PlayerYKey, player.position.y);
        PlayerPrefs.SetFloat(PlayerZKey, player.position.z);
        PlayerPrefs.SetInt(HasSavedGameKey, 1);
        PlayerPrefs.Save();

        Debug.Log("Game tersimpan dengan PlayerPrefs. Posisi player: " + player.position);
    }

    public void LoadPlayerPosition()
    {
        if (player == null)
        {
            Debug.LogWarning("Player belum dihubungkan ke SaveGameManager.");
            return;
        }

        bool hasSavedGame = PlayerPrefs.GetInt(HasSavedGameKey, 0) == 1;

        if (!hasSavedGame)
        {
            Debug.Log("Belum ada data save PlayerPrefs.");
            return;
        }

        float x = PlayerPrefs.GetFloat(PlayerXKey);
        float y = PlayerPrefs.GetFloat(PlayerYKey);
        float z = PlayerPrefs.GetFloat(PlayerZKey);

        player.position = new Vector3(x, y, z);

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        Debug.Log("Game diload dari PlayerPrefs. Posisi player: " + player.position);
    }

    public void DeleteSave()
    {
        PlayerPrefs.DeleteKey(PlayerXKey);
        PlayerPrefs.DeleteKey(PlayerYKey);
        PlayerPrefs.DeleteKey(PlayerZKey);
        PlayerPrefs.DeleteKey(HasSavedGameKey);
        PlayerPrefs.Save();

        Debug.Log("Data save PlayerPrefs dihapus.");
    }
}