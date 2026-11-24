using System.Runtime.CompilerServices;
#if HAS_POLYSPATIAL_SERIALIZATION
using Unity.PolySpatial.Extensions;
using Unity.PolySpatial.Serialization;
#endif
using UnityEngine.Scripting;

[assembly: InternalsVisibleTo("Unity.PolySpatial.Extensions.Runtime.Tests")]
[assembly: InternalsVisibleTo("Unity.PolySpatial.Extensions.Editor.Tests")]

#if HAS_POLYSPATIAL_SERIALIZATION
[assembly: PolySpatialSerialized(typeof(PolySpatialStereoFramebufferFeature))]
#endif
