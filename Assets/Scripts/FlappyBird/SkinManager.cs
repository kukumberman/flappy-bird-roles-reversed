using System.Collections.Generic;
using Injection;
using Project;
using Project.Config;

public sealed class SkinManager
{
    [Inject]
    private CurrencyManager _currencyManager;

    [Inject]
    private ProjectGameModel _gameModel;

    [Inject]
    private ProjectGameConfig _gameConfig;

    public void UnlockDefaultIfNeeded()
    {
        if (_gameModel.UnlockedSkins == null)
        {
            _gameModel.UnlockedSkins = new List<string>();
        }

        for (int i = 0; i < _gameConfig.GameSettings.UnlockedSkinsByDefault.Count; i++)
        {
            var id = _gameConfig.GameSettings.UnlockedSkinsByDefault[i];
            if (!_gameModel.UnlockedSkins.Contains(id))
            {
                _gameModel.UnlockedSkins.Add(id);
            }
        }
    }

    public void Save()
    {
        _gameModel.Save();
    }

    public bool TryPurchaseSkin(string id)
    {
        if (IsSkinUnlocked(id))
        {
            return false;
        }

        var skin = GetSkinById(id);

        if (skin == null)
        {
            return false;
        }

        if (_currencyManager.TotalCoins >= skin.Price)
        {
            _gameModel.UnlockedSkins.Add(skin.Id);
            _currencyManager.TotalCoins -= skin.Price;
            return true;
        }

        return false;
    }

    public bool IsSkinUnlocked(string id)
    {
        return _gameModel.UnlockedSkins.Contains(id);
    }

    public List<SerializedSkin> GetSkinsBySlot(SkinSlotType slotType)
    {
        var list = new List<SerializedSkin>();

        for (int i = 0, length = _gameConfig.GameSettings.Skins.Count; i < length; i++)
        {
            var skin = _gameConfig.GameSettings.Skins[i];
            if (skin.Slot == slotType)
            {
                list.Add(skin);
            }
        }

        return list;
    }

    public SerializedSkin GetSkinById(string id)
    {
        return _gameConfig.GameSettings.Skins.Find(skin => skin.Id == id);
    }
}
