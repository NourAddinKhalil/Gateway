using EBS.GeoDirectory.Samples;
using Xunit;

namespace EBS.GeoDirectory.MongoDB.Domains;

[Collection(MongoTestCollection.Name)]
public class MongoDBSampleDomain_Tests : SampleManager_Tests<GeoDirectoryMongoDbTestModule>
{

}
