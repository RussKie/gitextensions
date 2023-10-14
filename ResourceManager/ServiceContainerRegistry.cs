using System.ComponentModel.Design;
using ResourceManager.CommitDataRenders;

namespace ResourceManager;

public static class ServiceContainerRegistry
{
    public static void RegisterServices(ServiceContainer serviceContainer)
    {
        serviceContainer.AddService<ICommitDataBodyRenderer>(new CommitDataBodyRenderer(serviceContainer));
    }
}
