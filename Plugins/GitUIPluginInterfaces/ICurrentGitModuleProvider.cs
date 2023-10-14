namespace GitUIPluginInterfaces
{
    /// <summary>
    ///  Provides the ability to retrieve the current git module instance.
    /// </summary>
    public interface ICurrentGitModuleProvider
    {
        /// <summary>
        ///  Gets the current git module instance.
        /// </summary>
        IGitModule Get();
    }
}
