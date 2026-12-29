// Licensed to the .NET Foundation under one or more agreements. The .NET Foundation licenses this file to you under the MIT license. See the LICENSE.md file in the project root for more information.

namespace Microsoft.VisualStudio.IO;

public static class WindowsFileExplorerTests
{
    [Theory]
    [InlineData(@"C:\My Solution\Library\Library.csproj")]
    [InlineData(@"C:\My Analyzers\Analyzer.dll")]
    public static void OpenContainingFolder_ExistingFile_SelectsFileInWindowsExplorer(string path)
    {
        var fileSystem = Mock.Of<IFileSystem>(fs => fs.PathExists(path));
        var explorer = new Mock<WindowsFileExplorer>(fileSystem);
        string explorerPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe");

        explorer.Object.OpenContainingFolder(path);

        explorer.Verify(e => e.ShellExecute(string.Empty, explorerPath, $"/select,\"{path}\""), Times.Once);
    }
}
