using System;
using System.Collections.Generic;

namespace ProjectFindMonsterGirl
{
    [Serializable]
    public class Room
    {
        public List<Character> characterList { get; private set; }
        public Dictionary<int, Character> characterCollider2DIdDictionary { get; private set; }
        private CharacterFactory _characterFactory;

        public Room(CharacterFactory _characterFactory)
        {
            characterList = new();
            characterCollider2DIdDictionary = new();
            this._characterFactory = _characterFactory;
        }

        public void TakeInCharacter(CharacterModel _characterModel)
        {
            var _character = _characterFactory.GenerateCharacter(_characterModel);
            characterList.Add(_character);
            characterCollider2DIdDictionary.Add(_character.GetCollider2DInstanceID(), _character);
            _character.Initialize();
            _character.Start();
        }

        public void Tick()
        {
            int i;
            for (i = 0; i < characterList.Count; i++)
            {
                characterList[i].Tick();
            }
        }

        public void AllRoomCharactersCancel()
        {
            int i;
            for (i = 0; i < characterList.Count; i++)
            {
                characterList[i].Cancel();
            }
        }
    }
}