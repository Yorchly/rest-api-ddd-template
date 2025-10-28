using Template.Application.Mapper.Implementations.Configurations;

namespace Template.Application.Mapper.Interfaces.Configurations;

public class ObjectMapperConfiguration : IObjectMapperConfiguration
{
    public void RegisterMappings()
    {
        // Here you have to specify all the specific 
        // mappings that are more complex. You can create 
        // new classes to handle this mappings or add them 
        // here directly. This method will be called from 
        // ObjectMapper
    }
}
