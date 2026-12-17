using NUnit.Framework;

namespace SiTu8X.Narrative.Tests
{
    public sealed class CsvReaderTests
    {
        [Test]
        public void Parses_Simple_Rows()
        {
            var rows = CsvReader.Parse("a,b,c\n1,2,3\n");
            Assert.AreEqual(2, rows.Count);
            CollectionAssert.AreEqual(new[] { "1", "2", "3" }, rows[1]);
        }

        [Test]
        public void Quoted_Field_Keeps_Commas()
        {
            var rows = CsvReader.Parse("id,text\nX,\"Dạ, cháu chỉ hỏi đường thôi ạ.\"");
            Assert.AreEqual("Dạ, cháu chỉ hỏi đường thôi ạ.", rows[1][1]);
        }

        [Test]
        public void Escaped_Quotes_Become_Single_Quotes()
        {
            var rows = CsvReader.Parse("id,text\nX,\"Sổ nợ Bà Ba: \"\"Tiến 404 – 12 cốc\"\"\"");
            Assert.AreEqual("Sổ nợ Bà Ba: \"Tiến 404 – 12 cốc\"", rows[1][1]);
        }

        [Test]
        public void Quoted_Field_Keeps_Line_Breaks()
        {
            var rows = CsvReader.Parse("id,text,n\r\nX,\"dòng 1\r\ndòng 2\",z\r\nY,ok,w\r\n");
            Assert.AreEqual(3, rows.Count);
            Assert.AreEqual("dòng 1\r\ndòng 2", rows[1][1]);
            Assert.AreEqual("z", rows[1][2]);
            Assert.AreEqual("Y", rows[2][0]);
        }

        [Test]
        public void Strips_Bom_And_Handles_Missing_Trailing_Newline()
        {
            var rows = CsvReader.Parse("\uFEFFline_id,scene_id\nA,B");
            Assert.AreEqual("line_id", rows[0][0]);
            CollectionAssert.AreEqual(new[] { "A", "B" }, rows[1]);
        }

        [Test]
        public void Keeps_Empty_Fields_And_Skips_Blank_Lines()
        {
            var rows = CsvReader.Parse("a,b,c\n1,,3\n\n,,\n");
            Assert.AreEqual(3, rows.Count);
            CollectionAssert.AreEqual(new[] { "1", "", "3" }, rows[1]);
            CollectionAssert.AreEqual(new[] { "", "", "" }, rows[2]);
        }

        [Test]
        public void Lone_Cr_Line_Endings_Work()
        {
            var rows = CsvReader.Parse("a,b\r1,2\r");
            Assert.AreEqual(2, rows.Count);
        }

        [Test]
        public void Unterminated_Quote_Throws()
        {
            Assert.Throws<NarrativeDataException>(() => CsvReader.Parse("a\n\"open"));
        }

        [Test]
        public void Table_Reads_By_Header_Name()
        {
            var table = CsvTable.Parse("t.csv", "x,y\n1,2\n");
            Assert.AreEqual("2", table.Get(0, "y"));
            Assert.AreEqual(string.Empty, table.Get(0, "missing"));
        }
    }
}
