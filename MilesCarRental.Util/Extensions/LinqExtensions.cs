using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace MilesCarRental.Util.Extensions
{
    /// <summary>
    /// Extensiones LINQ utilitarias, neutrales y sin reglas de negocio.
    /// </summary>
    public static class LinqExtensions
    {
        /// <summary>
        /// Devuelve Enumerable.Empty si la secuencia es null (IEnumerable).
        /// </summary>
        public static IEnumerable<T> EmptyIfNull<T>(this IEnumerable<T>? source)
            => source ?? Enumerable.Empty<T>();

        /// <summary>
        /// Devuelve query vacío si es null (IQueryable).
        /// </summary>
        public static IQueryable<T> EmptyIfNull<T>(this IQueryable<T>? query)
            => query ?? Enumerable.Empty<T>().AsQueryable();

        /// <summary>
        /// True si la secuencia es null o no contiene elementos.
        /// </summary>
        public static bool IsNullOrEmpty<T>(this IEnumerable<T>? source)
        {
            if (source is null) return true;
            if (source is ICollection<T> c) return c.Count == 0;
            if (source is IReadOnlyCollection<T> rc) return rc.Count == 0;
            using var e = source.GetEnumerator();
            return !e.MoveNext();
        }

        /// <summary>
        /// Filtra elementos no nulos en secuencias de referencia.
        /// </summary>
        public static IEnumerable<T> WhereNotNull<T>(this IEnumerable<T?> source) where T : class
        {
            if (source is null)
            {
                yield break; // Termina la iteración, resultando en una secuencia vacía.
            }

            foreach (var item in source)
            {
                if (item is not null)
                {
                    yield return item;
                }
            }
        }

        /// <summary>
        /// Filtra HasValue y proyecta Value en secuencias de Nullable structs.
        /// </summary>
        public static IEnumerable<T> WhereHasValue<T>(this IEnumerable<T?> source) where T : struct
        {
            if (source is null)
            {
                yield break; // Termina la iteración, resultando en una secuencia vacía.
            }
            foreach (var item in source)
                if (item.HasValue)
                    yield return item.Value;
        }

        /// <summary>
        /// Divide la secuencia en lotes (batches) de tamaño fijo (size &gt; 0).
        /// </summary>
        public static IEnumerable<IReadOnlyList<T>> Batch<T>(this IEnumerable<T> source, int size)
        {
            if (source is null) throw new ArgumentNullException(nameof(source));
            if (size <= 0) throw new ArgumentOutOfRangeException(nameof(size));

            var buffer = new List<T>(size);
            foreach (var item in source)
            {
                buffer.Add(item);
                if (buffer.Count == size)
                {
                    yield return new ReadOnlyCollection<T>(buffer.ToArray());
                    buffer.Clear();
                }
            }
            if (buffer.Count > 0)
                yield return new ReadOnlyCollection<T>(buffer.ToArray());
        }

        /// <summary>
        /// Distintos por clave (no depende de System.Linq.DistinctBy para evitar conflictos de versión).
        /// </summary>
        public static IEnumerable<TSource> DistinctByKey<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IEqualityComparer<TKey>? comparer = null)
        {
            if (source is null) throw new ArgumentNullException(nameof(source));
            if (keySelector is null) throw new ArgumentNullException(nameof(keySelector));

            var seen = new HashSet<TKey>(comparer);
            foreach (var element in source)
            {
                if (seen.Add(keySelector(element)))
                    yield return element;
            }
        }

        /// <summary>
        /// Paginación para IQueryable. page inicia en 1.
        /// </summary>
        public static IQueryable<T> Page<T>(this IQueryable<T> query, int page, int pageSize)
        {
            if (query is null) throw new ArgumentNullException(nameof(query));
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 10;
            var skip = (page - 1) * pageSize;
            return query.Skip(skip).Take(pageSize);
        }

        /// <summary>
        /// Paginación para IEnumerable. page inicia en 1.
        /// </summary>
        public static IEnumerable<T> Page<T>(this IEnumerable<T> source, int page, int pageSize)
        {
            if (source is null) throw new ArgumentNullException(nameof(source));
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 10;
            var skip = (page - 1) * pageSize;
            return source.Skip(skip).Take(pageSize);
        }

        /// <summary>
        /// Convierte a IReadOnlyList de forma eficiente.
        /// </summary>
        public static IReadOnlyList<T> ToReadOnlyList<T>(this IEnumerable<T> source)
        {
            if (source is null) throw new ArgumentNullException(nameof(source));
            if (source is IReadOnlyList<T> ro) return ro;
            if (source is List<T> list) return list.AsReadOnly();
            return new ReadOnlyCollection<T>(source.ToList());
        }

        /// <summary>
        /// Ejecuta una acción por cada elemento (enumeración inmediata).
        /// </summary>
        public static void ForEach<T>(this IEnumerable<T> source, Action<T> action)
        {
            if (source is null) throw new ArgumentNullException(nameof(source));
            if (action is null) throw new ArgumentNullException(nameof(action));
            foreach (var item in source) action(item);
        }

        /// <summary>
        /// Obtiene el primer elemento si existe, sin lanzar excepción.
        /// </summary>
        public static bool TryFirst<T>(this IEnumerable<T> source, out T? value)
        {
            if (source is null) { value = default; return false; }
            using var e = source.GetEnumerator();
            if (e.MoveNext()) { value = e.Current; return true; }
            value = default; return false;
        }

        /// <summary>
        /// Obtiene un único elemento si hay exactamente uno; false en caso contrario.
        /// </summary>
        public static bool TrySingle<T>(this IEnumerable<T> source, out T? value)
        {
            if (source is null) { value = default; return false; }
            using var e = source.GetEnumerator();
            if (!e.MoveNext()) { value = default; return false; }
            var first = e.Current;
            if (e.MoveNext()) { value = default; return false; }
            value = first; return true;
        }
    }
}
