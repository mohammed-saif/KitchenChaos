using UnityEngine;

public class ClearCounter : BaseCounter {

    public override void Interact(Player player) {
        if (!HasKitchenObject()) {
            //counter has nothing on it
            if(player.HasKitchenObject()) {
                //player has something
                player.GetKitchenObject().SetKitchenObjectParent(this);
            }
            else {
                //player has nothing
            }
        }
        else {
            //counter has something on it
            if(player.HasKitchenObject()) {
                //player has something
            }
            else {
                //player has nothing
                GetKitchenObject().SetKitchenObjectParent(player);
            }
        }
    }

}