using System;

namespace _00_WorkFolder.KJS._00.Scripts
{
    public class CharacterListContext
    {
        public int selectedIndex = -1;
        public Action<int> onCellClicked;
        public Action OnOpen;
        public Action OnClose;
    }
}