namespace NW.Shared.Serialization
{
    /// <summary>A factory for <see cref="ISerializer{T}"/>.</summary>	
    public interface ISerializerFactory
    {

        /// <summary>Creates a <see cref="ISerializer{T}"/> instance.</summary>	
        ISerializer<T> Create<T>();
    
    }
}