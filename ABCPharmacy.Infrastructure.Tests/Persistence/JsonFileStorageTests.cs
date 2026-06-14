using ABCPharmacy.Infrastructure.Persistence;
using FluentAssertions;

namespace ABCPharmacy.Infrastructure.Tests.Persistence;

[TestFixture]
public class JsonFileStorageTests
{
    private JsonFileStorage _storage;
    private string _filePath;

    [SetUp]
    public void Setup()
    {
        _storage = new JsonFileStorage();

        _filePath = Path.Combine(
            Path.GetTempPath(),
            $"{Guid.NewGuid()}.json");
    }

    [TearDown]
    public void TearDown()
    {
        if (File.Exists(_filePath))
        {
            File.Delete(_filePath);
        }
    }

    [Test]
    public async Task ReadAsync_Should_Return_Empty_List_When_File_Does_Not_Exist()
    {
        var result = await _storage.ReadAsync<string>(_filePath);

        result.Should().BeEmpty();
    }

    [Test]
    public async Task WriteAsync_Should_Save_And_Read_Data()
    {
        var data = new List<string>
        {
            "Paracetamol",
            "Crocin"
        };

        await _storage.WriteAsync(_filePath, data);

        var result = await _storage.ReadAsync<string>(_filePath);

        result.Should().HaveCount(2);
        result.Should().Contain("Paracetamol");
    }
}