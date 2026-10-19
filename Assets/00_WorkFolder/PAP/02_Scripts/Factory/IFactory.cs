namespace _00_WorkFolder.PAP._02_Scripts.Factory
{
    public interface IFactory<TProduct, TRequest>
    {
        public TProduct Create(TRequest request);
    }
}