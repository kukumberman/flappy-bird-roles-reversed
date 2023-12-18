using System.Collections.Generic;
using Injection;
using Project;

public sealed class SkinManager
{
    [Inject]
    private CurrencyManager _currencyManager;

    [Inject]
    private ProjectGameModel _gameModel;

    [Inject]
    private GameConfigScriptableObject _config;

    private List<SkinScriptableObject> _allSkins = null;
    private List<SkinScriptableObject> _eyesSkins = null;
    private List<SkinScriptableObject> _faceSkins = null;
    private List<SkinScriptableObject> _headSkins = null;

    public List<SkinScriptableObject> EyesSkins => _eyesSkins;
    public List<SkinScriptableObject> FaceSkins => _faceSkins;
    public List<SkinScriptableObject> HeadSkins => _headSkins;

    public void UnlockDefaultIfNeeded()
    {
        if (_gameModel.UnlockedSkins == null)
        {
            _gameModel.UnlockedSkins = new List<string>();
        }

        EnsureAllSkinsPopulated();

        for (int i = 0, length = _allSkins.Count; i < length; i++)
        {
            if (_allSkins[i].Price.Amount <= 0)
            {
                var id = _allSkins[i].Id;

                if (!_gameModel.UnlockedSkins.Contains(id))
                {
                    _gameModel.UnlockedSkins.Add(id);
                }
            }
        }

        PrevalidateSlots();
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

        var userCurrency = _currencyManager.GetCurrency(skin.Price.Type);

        if (userCurrency.Amount >= skin.Price.Amount)
        {
            _gameModel.UnlockedSkins.Add(skin.Id);
            userCurrency.Amount -= skin.Price.Amount;

            var slot = GetSkinSlot(skin);
            SetSelectedSkin(skin.Id, slot);

            return true;
        }

        return false;
    }

    public bool IsSkinUnlocked(string id)
    {
        return _gameModel.UnlockedSkins.Contains(id);
    }

    public SkinSlotType GetSkinSlot(SkinScriptableObject skin)
    {
        if (_eyesSkins.Contains(skin))
        {
            return SkinSlotType.Eyes;
        }

        if (_faceSkins.Contains(skin))
        {
            return SkinSlotType.Face;
        }

        if (_headSkins.Contains(skin))
        {
            return SkinSlotType.Head;
        }

        return SkinSlotType.Head;
    }

    public List<SkinScriptableObject> GetSkinsBySlot(SkinSlotType slotType)
    {
        var list = new List<SkinScriptableObject>();

        if (slotType == SkinSlotType.Eyes)
        {
            list.AddRange(_config.EyesSkins);
        }
        else if (slotType == SkinSlotType.Face)
        {
            list.AddRange(_config.FaceSkins);
        }
        else if (slotType == SkinSlotType.Head)
        {
            list.AddRange(_config.HeadSkins);
        }

        return list;
    }

    public SkinScriptableObject GetSkinById(string id)
    {
        EnsureAllSkinsPopulated();

        return _allSkins.Find(skin => skin.Id == id);
    }

    public void ApplySkin(BirdSkinPreview preview)
    {
        var face = GetSkinById(_gameModel.FaceSkin);
        preview.ApplySkin(face, SkinSlotType.Face);

        var head = GetSkinById(_gameModel.HeadSkin);
        preview.ApplySkin(head, SkinSlotType.Head);

        var eyes = GetSkinById(_gameModel.EyesSkin);
        preview.ApplySkin(eyes, SkinSlotType.Eyes);
    }

    public void SetSelectedSkin(string id, SkinSlotType slot)
    {
        if (slot == SkinSlotType.Face)
        {
            _gameModel.FaceSkin = id;
        }
        else if (slot == SkinSlotType.Head)
        {
            _gameModel.HeadSkin = id;
        }
        else if (slot == SkinSlotType.Eyes)
        {
            _gameModel.EyesSkin = id;
        }
    }

    public SkinScriptableObject GetSelectedSkin(SkinSlotType slot)
    {
        if (slot == SkinSlotType.Face)
        {
            return GetSkinById(_gameModel.FaceSkin);
        }
        else if (slot == SkinSlotType.Head)
        {
            return GetSkinById(_gameModel.HeadSkin);
        }
        else if (slot == SkinSlotType.Eyes)
        {
            return GetSkinById(_gameModel.EyesSkin);
        }

        return null;
    }

    private void EnsureAllSkinsPopulated()
    {
        if (_allSkins == null)
        {
            _allSkins = new List<SkinScriptableObject>(777);

            _allSkins.AddRange(_config.EyesSkins);
            _allSkins.AddRange(_config.FaceSkins);
            _allSkins.AddRange(_config.HeadSkins);
        }

        if (_eyesSkins == null)
        {
            _eyesSkins = new List<SkinScriptableObject>(_config.EyesSkins);
        }

        if (_faceSkins == null)
        {
            _faceSkins = new List<SkinScriptableObject>(_config.FaceSkins);
        }

        if (_headSkins == null)
        {
            _headSkins = new List<SkinScriptableObject>(_config.HeadSkins);
        }
    }

    private void PrevalidateSlots()
    {
        if (!IsSkinUnlocked(_gameModel.EyesSkin))
        {
            _gameModel.EyesSkin = null;
        }

        if (!IsSkinUnlocked(_gameModel.FaceSkin))
        {
            _gameModel.FaceSkin = null;
        }

        if (!IsSkinUnlocked(_gameModel.HeadSkin))
        {
            _gameModel.HeadSkin = null;
        }
    }
}
