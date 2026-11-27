using NUnit.Framework;
using OfficeWorker.Core;

namespace OfficeWorker.Tests.EditMode
{
    public class KoreanNumberFormatterTests
    {
        [Test]
        public void Format_BasicAndInvalidValues()
        {
            Assert.AreEqual("0원", KoreanNumberFormatter.Format(0d));
            Assert.AreEqual("999원", KoreanNumberFormatter.Format(999d));
            Assert.AreEqual("-500원", KoreanNumberFormatter.Format(-500d));
            Assert.AreEqual("0원", KoreanNumberFormatter.Format(double.NaN));
            Assert.AreEqual("0원", KoreanNumberFormatter.Format(double.PositiveInfinity));
            Assert.AreEqual("1,250", KoreanNumberFormatter.Format(1250d, withWon: false));
        }

        [Test]
        public void Format_KoreanUnits_UpToGyeongAndBeyond()
        {
            Assert.AreEqual("1만원", KoreanNumberFormatter.Format(10_000d));
            Assert.AreEqual("1.25만원", KoreanNumberFormatter.Format(12_500d));
            Assert.AreEqual("125만원", KoreanNumberFormatter.Format(1_250_000d));
            Assert.AreEqual("1억원", KoreanNumberFormatter.Format(1e8));
            Assert.AreEqual("1.5조원", KoreanNumberFormatter.Format(1.5e12));
            Assert.AreEqual("1경원", KoreanNumberFormatter.Format(1e16));
            Assert.AreEqual("1해원", KoreanNumberFormatter.Format(1e20));
        }
    }
}
