using EBS.GeoDirectory.MongoDB;
using EBS.GeoDirectory.Samples;
using Xunit;

namespace EBS.GeoDirectory.MongoDb.Applications;

[Collection(MongoTestCollection.Name)]
public class MongoDBSampleAppService_Tests : SampleAppService_Tests<GeoDirectoryMongoDbTestModule>
{

}
