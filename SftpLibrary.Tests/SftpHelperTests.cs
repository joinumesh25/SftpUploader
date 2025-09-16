using NUnit.Framework;
using SftpLibrary;

namespace SftpLibrary.Tests
{
    [TestFixture]
    public class SftpHelperTests
    {
        private string host = SftpHelper.GetConfig("SftpHostName");
        private int port = int.Parse(SftpHelper.GetConfig("SftpPort"));
        private string ip = SftpHelper.GetConfig("SftpIpAddress");
        private string username = "your_username";
        private string password = "your_password";
        private string testFile = "test.txt";
        private string destPath = "/upload/test.txt";

        [Test]
        public void TestVerifySftpConnection()
        {
            bool result = SftpHelper.VerifySftpConnection(host, port, username, password);
            Assert.IsTrue(result);
        }

        [Test]
        public void TestUploadFileByIp()
        {
            Assert.DoesNotThrow(() =>
                SftpHelper.UploadFileByIp(ip, port, testFile, destPath, username, password));
        }

        [Test]
        public void TestUploadFileByDomain()
        {
            Assert.DoesNotThrow(() =>
                SftpHelper.UploadFileByDomain(host, port, testFile, destPath, username, password));
        }
    }
}