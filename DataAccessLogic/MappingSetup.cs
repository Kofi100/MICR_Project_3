using System;

using System.Linq;
using Dapper;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;

namespace DataAccessLogic
{

    /// <summary>
    /// Data Transfer Object Mapping
    /// </summary>
    public static class MappingSetup
    {
        /// <summary>
        /// Retrieves PropertyInfo instance from type that was embellished with the ColumnAttribute attribute with the specified column name
        /// </summary>
        /// <param name="type">Type</param>
        /// <param name="columnName">ColumnName</param>
        /// <returns></returns>
        private static PropertyInfo GetPropertyWithAttribute(Type type, string columnName)
            => type.GetProperties()
                   .FirstOrDefault(prop => prop.GetCustomAttribute<ColumnAttribute>(true)?.Name == columnName);

        /// <summary>
        /// Create a custom Property maps for each property embellished with ColumnAttribute attribute
        /// </summary>
        /// <param name="entityType"></param>
        /// <returns></returns>
        private static CustomPropertyTypeMap GetCustomPropertyMap(this Type entityType) => new CustomPropertyTypeMap(entityType, GetPropertyWithAttribute);

        /// <summary>
        /// Create a Dapper Mapping construct for the specified type
        /// </summary>
        /// <param name="entityType"></param>
        public static void CreateDapperTypeMap(this Type entityType)=> SqlMapper.SetTypeMap(entityType, entityType.GetCustomPropertyMap());


        /// <summary>
        /// Map types withing assembly
        /// </summary>
        /// <param name="assembly"></param>
        public static void CreateTypeMapsFromAssembly(this Assembly assembly)
                 => assembly.GetTypes()
                .ToList()
                .ForEach(type => MappingSetup.CreateDapperTypeMap(type));
    }
}
