namespace _00_WorkFolder.PAP._02_Scripts.UI
{
    public class ItemData
    {
        public string Message { get; }
        public ItemData(string message) => Message = message;
    }

    // 셀 <-> 스크롤뷰 공유 상태
    public class Context
    {
        public int SelectedIndex = -1;
        public System.Action<int> OnCellClicked;
    }
}