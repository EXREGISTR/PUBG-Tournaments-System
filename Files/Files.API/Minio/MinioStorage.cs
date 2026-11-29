using Microsoft.Extensions.Options;
using Minio;
using Minio.DataModel.Args;
using Minio.Exceptions;

namespace Files.API.Minio;

public class MinioStorage {
    private readonly IMinioClient minioClient;
    private readonly MinioConfig config;

    public MinioStorage(IOptions<MinioConfig> config) {
        this.config = config.Value;
        
        minioClient = new MinioClient()
            .WithEndpoint(this.config.Endpoint)
            .WithCredentials(this.config.AccessKey, this.config.SecretKey)
            .WithSSL(false)
            .Build();
    }

    public async Task<string> Upload(IFormFile file) {
        var objectName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

        await using var stream = file.OpenReadStream();

        var putObjectArgs = new PutObjectArgs()
            .WithBucket(config.BucketName)
            .WithObject(objectName)
            .WithStreamData(stream)
            .WithObjectSize(stream.Length)
            .WithContentType(file.ContentType);

        await minioClient.PutObjectAsync(putObjectArgs);

        return objectName;
    }
    
    public async Task<(Stream Stream, string ContentType)?> Download(string objectName) {
        try {
            var statArgs = new StatObjectArgs()
                .WithBucket(config.BucketName)
                .WithObject(objectName);
        
            var stat = await minioClient.StatObjectAsync(statArgs);

            var memoryStream = new MemoryStream();
            var getArgs = new GetObjectArgs()
                .WithBucket(config.BucketName)
                .WithObject(objectName)
                .WithCallbackStream(stream => stream.CopyTo(memoryStream));

            await minioClient.GetObjectAsync(getArgs);
        
            memoryStream.Position = 0;
        
            var contentType = stat.ContentType ?? "application/octet-stream";
            return (memoryStream, contentType);
        }
        catch (MinioException) {
            return null;
        }
    }
}