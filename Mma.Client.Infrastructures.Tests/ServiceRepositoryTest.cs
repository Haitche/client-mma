namespace Mma.Client.Infrastructures.Tests;

using System;
using System.IO;
using System.Linq;
using repositories;
using NUnit.Framework;


[TestFixture]
public class ServiceRepositoryTests
{
    private string _tempDir = default!;
    private string _csvPath = default!;
    private string _repoPathArg = default!; // path passed to ServiceRepository (must end with separator)

    [SetUp]
    public void SetUp()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), "svc-repo-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDir);

        _csvPath = Path.Combine(_tempDir, "services.csv");
        // Repository uses path + "services.csv", so ensure trailing separator
        _repoPathArg = _tempDir.EndsWith(Path.DirectorySeparatorChar.ToString())
            ? _tempDir
            : _tempDir + Path.DirectorySeparatorChar;
    }

    [TearDown]
    public void TearDown()
    {
        try
        {
            if (Directory.Exists(_tempDir))
            {
                Directory.Delete(_tempDir, true);
            }
        }
        catch { /* best effort */ }
    }

    [Test]
    public void GetServices_ShouldParseAllValidLines_WithHeader()
    {
        // Arrange
        File.WriteAllText(_csvPath,
            "ServiceId;NomDeService\n" +
            "S1;Projecteur\n" +
            "S2;Materiel sonore\r\n" +
            "S3;Cafe et boissons\n" +
            "S4;Nourriture\n");

        var repo = new ServiceRepository(_repoPathArg);

        // Act
        var result = repo.GetServices().Skip(1).ToList();

        // Assert
        Assert.That(result, Has.Count.EqualTo(4));
        Assert.That(result.Select(s => s.ServiceId), Is.EqualTo(new[] { "S1", "S2", "S3", "S4" }));
        Assert.That(result.Select(s => s.NomDeService), Is.EqualTo(
            new[] { "Projecteur", "Materiel sonore", "Cafe et boissons", "Nourriture" }));
    }

    [Test]
    public void GetServices_EmptyFile_ReturnsEmptySequence()
    {
        // Arrange: empty CSV (no header)
        File.WriteAllText(_csvPath, string.Empty);

        var repo = new ServiceRepository(_repoPathArg);

        // Act
        var result = repo.GetServices().ToList();

        // Assert
        Assert.That(result, Is.Empty);
    }

    [Test]
    public void GetServices_FileIsNotLockedAfterEnumerationCompletes()
    {
        // Arrange
        File.WriteAllText(_csvPath, "ServiceId;NomDeService\nS1;Service1\nS2;Service2\n");

        var repo = new ServiceRepository(_repoPathArg);

        // Act: fully enumerate to ensure the iterator disposes the StreamReader
        var all = repo.GetServices().Skip(1).ToList();

        // Assert: we can open the file exclusively, proving it’s not locked
        Assert.DoesNotThrow(() =>
        {
            using var fs = new FileStream(_csvPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
        });

        Assert.That(all, Has.Count.EqualTo(2));
        Assert.That(all[0].ServiceId, Is.EqualTo("S1"));
        Assert.That(all[1].ServiceId, Is.EqualTo("S2"));
    }
}


