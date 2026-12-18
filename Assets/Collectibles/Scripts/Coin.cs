// Une pièce : ajoute sa valeur au compteur du GameManager.
public class Coin : Collectible
{
    protected override void OnCollect()
    {
        GameManager.Instance.AddCoins(data.value);
    }
}
