namespace _00_WorkFolder.KJS._00.Scripts.AudioManager
{
    public struct SfxData
    {
        public string SfxName;
        public float Pitch ;
        public float Volume;

        public SfxData(string sfxName, float volume,float pitch)
        {
            SfxName = sfxName;
            Pitch = pitch;
            Volume = volume;
        }
    }
}