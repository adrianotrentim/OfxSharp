using System.IO;
using System.Linq;
using NUnit.Framework;
using OfxSharpLib;

namespace OFXSharp.Tests
{
    [TestFixture]
    public class MemoryStreamParseTest
    {
        [Test]
        public void CanParseMemoryStream()
        {
            var parser = new OfxDocumentParser();
            var bytes = File.ReadAllBytes(@"bb.ofx");
            var stream = new MemoryStream(bytes);

            var ofxDocument = parser.Import(stream);
            Assert.AreEqual(3, ofxDocument.Transactions.Count());
        }

        [Test]
        public void DetectsWindows1252EncodingFromHeader()
        {
            // bb.ofx tem CHARSET:1252 e acentos; sem a detecção, no .NET Core
            // Encoding.Default é UTF-8 e os acentos viram '�'
            var parser = new OfxDocumentParser();
            var stream = new MemoryStream(File.ReadAllBytes(@"bb.ofx"));

            var ofxDocument = parser.Import(stream);
            CollectionAssert.AreEqual(new[] { "Transferência Agendada", "Compra com Cartão", "Saque" },
                ofxDocument.Transactions.Select(x => x.Memo.Trim()).ToList());
        }
    }
}
