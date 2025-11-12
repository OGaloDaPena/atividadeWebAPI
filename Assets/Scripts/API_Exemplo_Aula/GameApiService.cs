using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public class GameApiService
{
    private readonly HttpClient httpClient;
    private const string BASE_URL = "http://localhost:5158/api/player";

    public GameApiService()
    {
        httpClient = new HttpClient();
        Debug.Log("GameApiService iniciada");
    }

    /// <summary>
    /// Busca todos os players
    /// </summary>
    public async Task<Player[]> GetTodosJogadores()
    {
        try
        {
            string url = BASE_URL;
            Debug.Log($"pegue todos: {url}");

            HttpResponseMessage response = await httpClient.GetAsync(url);
            Debug.Log($"status: {response.StatusCode}");

            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();
            Debug.Log($"resposta: {json}");

            string wrappedJson = $"{{\"players\":{json}}}";
            PlayerArray playerArray = JsonUtility.FromJson<PlayerArray>(wrappedJson);

            Debug.Log($"usuarios encontrados: {playerArray.players?.Length ?? 0}");
            return playerArray.players;
        }
        catch (Exception ex)
        {
            Debug.LogError($"error em pegar todos: {ex.Message}");
            return new Player[0];
        }
    }

    /// <summary>
    /// Busca um player específico
    /// </summary>
    public async Task<Player> GetJogador(string id)
    {
        try
        {
            string url = $"{BASE_URL}/{id}";
            Debug.Log($"pegar usuario: {url}");

            HttpResponseMessage response = await httpClient.GetAsync(url);
            Debug.Log($"status: {response.StatusCode}");

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                Debug.Log($"usuario {id} nao encontrado");
                return null;
            }

            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();
            Debug.Log($"resposta: {json}");

            Player player = JsonUtility.FromJson<Player>(json);
            Debug.Log($"usuario carregado: {player.id}");
            return player;
        }
        catch (Exception ex)
        {
            Debug.LogError($"erro pegar usuario: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Atualiza dados do player
    /// </summary>
    public async Task<Player> AtualizarJogador(string id, Player player)
    {
        try
        {
            string url = $"{BASE_URL}/{id}";
            string json = JsonUtility.ToJson(player);

            Debug.Log($"put atualizado: {url}");
            Debug.Log($"json enviado: {json}");

            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = await httpClient.PutAsync(url, content);

            Debug.Log($"status: {response.StatusCode}");

            if (response.IsSuccessStatusCode)
            {
                string responseJson = await response.Content.ReadAsStringAsync();
                Debug.Log($"resposta: {responseJson}");

                Player playerAtualizado = JsonUtility.FromJson<Player>(responseJson);
                Debug.Log($"atualizado: {playerAtualizado.id}");
                return playerAtualizado;
            }
            else
            {
                string errorContent = await response.Content.ReadAsStringAsync();
                Debug.LogError($" error HTTP {response.StatusCode}: {errorContent}");
                return null;
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"excecao atualizado: {ex.Message}");
            Debug.LogError($"stack trace: {ex.StackTrace}");
            return null;
        }
    }

    /// <summary>
    /// Cria novo player - MÉTODO CORRIGIDO
    /// </summary>
    public async Task<Player> CriarJogador(Player player)
    {
        try
        {
            string url = BASE_URL;
            string json = JsonUtility.ToJson(player);

            Debug.Log($"criar post: {url}");
            Debug.Log($" json enviado: {json}");

            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = await httpClient.PostAsync(url, content);

            Debug.Log($"status: {response.StatusCode}");

            if (response.IsSuccessStatusCode)
            {
                string responseJson = await response.Content.ReadAsStringAsync();
                Debug.Log($" RESPOSTA: {responseJson}");

                Player playerCriado = JsonUtility.FromJson<Player>(responseJson);
                Debug.Log($" PLAYER CRIADO COM ID: {playerCriado?.id}");
                return playerCriado;
            }
            else
            {
                string errorContent = await response.Content.ReadAsStringAsync();
                Debug.LogError($" ERRO HTTP {response.StatusCode}: {errorContent}");
                return null;
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($" EXCEÇÃO CRIAR: {ex.Message}");
            Debug.LogError($" STACK TRACE: {ex.StackTrace}");
            return null;
        }
    }

    /// <summary>
    /// Remove um player
    /// </summary>
    public async Task<bool> RemoverJogador(string id)
    {
        try
        {
            string url = $"{BASE_URL}/{id}";
            Debug.Log($" DELETADO: {url}");

            HttpResponseMessage response = await httpClient.DeleteAsync(url);
            Debug.Log($" STATUS: {response.StatusCode}");

            response.EnsureSuccessStatusCode();

            Debug.Log($" PLAYER {id} REMOVIDO");
            return true;
        }
        catch (Exception ex)
        {
            Debug.LogError($" ERROR DELETADO: {ex.Message}");
            return false;
        }
    }

    public void Dispose()
    {
        httpClient?.Dispose();
        Debug.Log(" GameApiService DISPOSED");
    }
}

[System.Serializable]
public class PlayerArray
{
    public Player[] players;
}