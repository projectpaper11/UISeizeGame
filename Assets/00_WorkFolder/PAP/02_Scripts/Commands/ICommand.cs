namespace _00_WorkFolder.PAP._02_Scripts.Commands
{
    public interface ICommand
    {
        public bool CanExecute();
        public void Execute();
    }
}
