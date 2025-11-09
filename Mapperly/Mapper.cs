using System;
using System.Linq;

namespace Mapperly
{
    public static class Mapper
    {
        public static TDestination Map<TSource, TDestination>(TSource source)
            where TDestination : new()
        {
            if (source == null)
                throw new ArgumentNullException(nameof(source));

            var destination = new TDestination();
            var sourceProps = typeof(TSource).GetProperties();
            var destProps = typeof(TDestination).GetProperties();

            foreach (var sp in sourceProps)
            {
                var dp = destProps.FirstOrDefault(p =>
                    p.Name == sp.Name &&
                    p.PropertyType == sp.PropertyType &&
                    p.CanWrite);

                if (dp != null)
                    dp.SetValue(destination, sp.GetValue(source));
            }

            return destination;
        }
    }
}
