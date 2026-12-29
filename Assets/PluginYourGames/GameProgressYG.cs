namespace YG
{
    // Keep game fields outside the Storage module so reinstalling it preserves the schema.
    public partial class SavesYG
    {
        public int coins;
        public int[] upgradeLevels = new int[6];
    }

    public static partial class YG2
    {
        public static bool IsProgressLoaded =>
            UnityEngine.Application.isEditor || !infoYG.Storage.saveCloud ||
            (cloudLoadResolved && !cloudLoadFailed);

        public static bool HasProgressLoadFailed => cloudLoadFailed;
    }
}
