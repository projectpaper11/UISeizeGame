namespace _00_WorkFolder.KJS._00.Scripts.AudioManager
{
    public struct BgmData
    {
        public string BGMName;
        public float Pitch;
        public float Volume;

        public BgmData(string bgmName, float volume, float pitch)
        {
            BGMName = bgmName;
            Pitch = pitch;
            Volume = volume;
        }
    }
}