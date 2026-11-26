using Code.Dialogue;
using Code.Setting;

namespace EventSystem
{
    public class DialogueEvents
    {
        public static SpeechStartRequestEvent SpeechStartRequestEvent = new SpeechStartRequestEvent();
        public static SpeechEndEvent SpeechEndEvent = new SpeechEndEvent();
        public static SpeechShowEvent SpeechShowEvent = new SpeechShowEvent();
        public static SpeechInputEvent SpeechInputEvent = new SpeechInputEvent();
        
        public static DialogueStartRequestEvent DialogueStartRequestEvent = new DialogueStartRequestEvent();
        public static DialogueEndEvent DialogueEndEvent = new DialogueEndEvent();
        public static DialogueShowEvent DialogueShowEvent = new DialogueShowEvent();
        public static DialogueInputEvent DialogueInputEvent = new DialogueInputEvent();
        
        public static FragmentShowRequestEvent FragmentShowRequestEvent = new FragmentShowRequestEvent();
        public static FragmentEndEvent FragmentEndEvent = new FragmentEndEvent();
        public static FragmentShowEvent FragmentShowEvent = new FragmentShowEvent();
    }

    #region Speech

    public class SpeechStartRequestEvent : GameEvent
    {
        public string DialogueID;
        public SpeechPositionData[] Position;

        /// <param name="dialogueID">다이얼로그 시작하는 부분의 ID. 다이얼로그 시트에서 확인 가능</param>
        /// <param name="position">말하는 캐릭터의 머리 꼭대기 좌표 보내주면 됨</param>
        public SpeechStartRequestEvent Initializer(string dialogueID, SpeechPositionData position)
        {
            DialogueID = dialogueID;
            Position = new[] { position };
            return this;
        }

        /// <param name="dialogueID">다이얼로그 시작하는 부분의 ID. 다이얼로그 시트에서 확인 가능</param>
        /// <param name="position">말하는 캐릭터의 머리 꼭대기 좌표. 다이얼로그 시트의 인덱스 번호에 맞춰서 보내줘야함(플레이어는 안 보내줘도 됨) </param>
        public SpeechStartRequestEvent Initializer(string dialogueID, SpeechPositionData[] position)
        {
            DialogueID = dialogueID;
            Position = position;
            return this;
        }
    }

    public class SpeechEndEvent : GameEvent
    {
    }

    public class SpeechShowEvent : GameEvent
    {
        public string Text;
        public SpeechPositionData Position;
        public LanguageType Language;
        public CharacterDataSO Character;

        public SpeechShowEvent Initializer(string text, SpeechPositionData position, LanguageType language, CharacterDataSO character)
        {
            Text = text;
            Position = position;
            Language = language;
            Character = character;
            return this;
        }
    }

    public class SpeechInputEvent : GameEvent
    {
        public int ChoiceIndex;

        public SpeechInputEvent Initializer(int choiceIndex = 0)
        {
            ChoiceIndex = choiceIndex;
            return this;
        }
    }

    #endregion

    #region Dialogue

    public class DialogueStartRequestEvent : GameEvent
    {
        public string DialogueID;

        public DialogueStartRequestEvent Initializer(string dialogueID)
        {
            DialogueID = dialogueID;
            return this;
        }
    }
    public class DialogueEndEvent : GameEvent{}

    public class DialogueShowEvent : GameEvent
    {
        public string Text;
        public string[] ChoicesText;
        public int Side;
        public CharacterDataSO Character;

        public DialogueShowEvent Initializer(string text, string[] choices, int isOnLeft,  CharacterDataSO character)
        {
            Text = text;
            ChoicesText = choices;
            Side = isOnLeft;
            Character = character;
            return this;
        }
    }
    
    public class DialogueInputEvent : GameEvent
    {
        public int ChoiceIndex;

        public DialogueInputEvent Initializer(int choiceIndex = 0)
        {
            ChoiceIndex = choiceIndex;
            return this;
        }
    }
    #endregion

    #region Fragment

    public class FragmentShowRequestEvent : GameEvent
    {
        public string FragmentID;

        public FragmentShowRequestEvent Initializer(string fragmentID)
        {
            FragmentID = fragmentID;
            return this;
        }
    }

    public class FragmentEndEvent : GameEvent
    {
    }

    public class FragmentShowEvent : GameEvent
    {
        public string Title;
        public string Body;

        public FragmentShowEvent Initializer(string title, string body)
        {
            Title = title;
            Body = body;
            return this;
        }
    }
    
    #endregion
}
