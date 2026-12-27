namespace JJ.Business.Synthesizer.Tests.Technical
{
    [TestClass]
    [TestCategory("Technical")]
    public class NameWishesTests
    {
        [TestMethod]
        public void TestFileNameWithoutExtension()
        {
            const string input = @"C:\Repositories\JJ.Synthesizer\Business\JJ.Business.Synthesizer.Tests\bin\Release\Additive_Metallophone_Jingle.wav";

            const string expected = "Additive_Metallophone_Jingle";
            
            AssertHelper.AreEqual(expected, () => Path.GetFileNameWithoutExtension(input));
        }
        
        [TestMethod]
        public void TestPrettifyFileNameExtensionRemoval()
        {
            const string input = @"C:\Repositories\JJ.Synthesizer\Business\JJ.Business.Synthesizer.Tests\bin\Release\Additive_Metallophone_Jingle.wav";

            const string expected = @"Additive Metallophone Jingle";
            
            AssertHelper.AreEqual(expected, () => NameWishes.PrettifyName(input));
        }
    }
}
