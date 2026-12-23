using FinTrackr.Infrastructure;

namespace FinTrackr.UnitTests.Infrastructure;

[TestClass]
public class InfrastructureSettingsTests
{
    [TestMethod]
    public void Parse_WithDefaultOptions_ShouldUseDataDirectoryOfApplication()
    {
        // Act
        var settings = InfrastructureSettings.Parse(new InfrastructureOptions());

        // Assert
        settings.DataDirectoryPath.Should().Be(Path.Combine(AppContext.BaseDirectory, "data"));
        settings.DatabaseFileName.Should().Be("fintrackr.db");
    }

    [TestMethod]
    public void Parse_WithRelativeDataDirectory_ShouldResolveItFromApplicationDirectory()
    {
        // Arrange
        var options = new InfrastructureOptions { DataDirectory = Path.Combine("parent", "..", "custom") };

        // Act
        var settings = InfrastructureSettings.Parse(options);

        // Assert
        settings.DataDirectoryPath.Should().Be(Path.Combine(AppContext.BaseDirectory, "custom"));
    }

    [TestMethod]
    public void Parse_WithAbsoluteDataDirectory_ShouldKeepIt()
    {
        // Arrange
        var dataDirectory = Path.Combine(Path.GetTempPath(), "fintrackr");
        var options = new InfrastructureOptions { DataDirectory = dataDirectory };

        // Act
        var settings = InfrastructureSettings.Parse(options);

        // Assert
        settings.DataDirectoryPath.Should().Be(dataDirectory);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    public void Parse_WithEmptyDataDirectory_ShouldThrowErrorNamingDataDirectory(string dataDirectory)
    {
        // Arrange
        var options = new InfrastructureOptions { DataDirectory = dataDirectory };

        // Act
        var act = () => InfrastructureSettings.Parse(options);

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .Which.Message.Should().Be($"Incorrect 'Infrastructure:DataDirectory' option : '{dataDirectory}'. Cannot be empty.");
    }

    [TestMethod]
    [DataRow("")]
    [DataRow(".db")]
    [DataRow("fintrackr")]
    [DataRow("fintrackr.sqlite")]
    [DataRow("fin trackr.db")]
    [DataRow("../fintrackr.db")]
    public void Parse_WithInvalidDatabaseFileName_ShouldThrowErrorNamingDatabaseFileName(string databaseFileName)
    {
        // Arrange
        var options = new InfrastructureOptions { DatabaseFileName = databaseFileName };

        // Act
        var act = () => InfrastructureSettings.Parse(options);

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .Which.Message.Should().Be($"Incorrect 'Infrastructure:DatabaseFileName' option : '{databaseFileName}'. Expected format : 'file-name_example01.db'.");
    }

    [TestMethod]
    public void Parse_WithAllowedCharactersInDatabaseFileName_ShouldKeepIt()
    {
        // Arrange
        var options = new InfrastructureOptions { DatabaseFileName = "My_file-01.db" };

        // Act
        var settings = InfrastructureSettings.Parse(options);

        // Assert
        settings.DatabaseFileName.Should().Be("My_file-01.db");
    }
}
