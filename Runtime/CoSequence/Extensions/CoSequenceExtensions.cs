namespace Common.Coroutines
{
    public static class CoSequenceExtensions
    {
        public static void Play(this CoSequenceBase self, bool immediate)
        {
            if (immediate)
            {
                self.Build().Immediate();
            }
            else
            {
                self.Build().Start(self);
            }
        }
    }
}
