using PowerAzureRun.Shared.Util;


namespace Community.PowerToys.Run.Plugin.PowerAzureRun.UnitTests;

#pragma warning disable VSSpell001 // Spell Check
[TestClass]
public sealed class StringExtensionTests
{
    [ClassInitialize]
    public static void ClassInit(TestContext context)
    {
        // This method is called once for the test class, before any tests of the class are run.
    }

    [TestInitialize]
    public void TestInit()
    {
        // This method is called before each test method.
    }

    [TestMethod]
    public void TestBold()
    {
        const string Base = @"ABCDEFGHIJKLMNOPQRSTUVWXYZ abcdefghijklmnopqrstuvwxyz 0123456789 !!!";

        Assert.AreEqual(@"𝗔𝗕𝗖𝗗𝗘𝗙𝗚𝗛𝗜𝗝𝗞𝗟𝗠𝗡𝗢𝗣𝗤𝗥𝗦𝗧𝗨𝗩𝗪𝗫𝗬𝗭 𝗮𝗯𝗰𝗱𝗲𝗳𝗴𝗵𝗶𝗷𝗸𝗹𝗺𝗻𝗼𝗽𝗾𝗿𝘀𝘁𝘂𝘃𝘄𝘅𝘆𝘇 𝟬𝟭𝟮𝟯𝟰𝟱𝟲𝟳𝟴𝟵 !!!", Base.Bold());
        Assert.AreEqual(@"𝘈𝘉𝘊𝘋𝘌𝘍𝘎𝘏𝘐𝘑𝘒𝘓𝘔𝘕𝘖𝘗𝘘𝘙𝘚𝘛𝘜𝘝𝘞𝘟𝘠𝘡 𝘢𝘣𝘤𝘥𝘦𝘧𝘨𝘩𝘪𝘫𝘬𝘭𝘮𝘯𝘰𝘱𝘲𝘳𝘴𝘵𝘶𝘷𝘸𝘹𝘺𝘻 0123456789 !!!", Base.Italic());
        Assert.AreEqual(@"𝘼𝘽𝘾𝘿𝙀𝙁𝙂𝙃𝙄𝙅𝙆𝙇𝙈𝙉𝙊𝙋𝙌𝙍𝙎𝙏𝙐𝙑𝙒𝙓𝙔𝙕 𝙖𝙗𝙘𝙙𝙚𝙛𝙜𝙝𝙞𝙟𝙠𝙡𝙢𝙣𝙤𝙥𝙦𝙧𝙨𝙩𝙪𝙫𝙬𝙭𝙮𝙯 0123456789 !!!", Base.BoldItalic());
        Assert.AreEqual(@"A͟B͟C͟D͟E͟F͟G͟H͟I͟J͟K͟L͟M͟N͟O͟P͟Q͟R͟S͟T͟U͟V͟W͟X͟Y͟Z͟ a͟b͟c͟d͟e͟f͟g͟h͟i͟j͟k͟l͟m͟n͟o͟p͟q͟r͟s͟t͟u͟v͟w͟x͟y͟z͟ 0͟1͟2͟3͟4͟5͟6͟7͟8͟9͟ !͟!͟!͟", Base.Underline());
    }

    [TestMethod]
    public void TestSubstrings()
    {
        const string Base = "ABC:DEF:GHI";

        Assert.AreEqual("ABC", Base.SubstringBefore(":"));
        Assert.AreEqual("ABC:DEF", Base.SubstringBeforeLast(":"));
        Assert.AreEqual(4, Base.IndexAfter(":"));
        Assert.AreEqual(8, Base.IndexAfterLast(":"));
        Assert.AreEqual("DEF:GHI", Base.SubstringAfter(":"));
        Assert.AreEqual("GHI", Base.SubstringAfterLast(":"));
        Assert.AreEqual("DEF", Base.SubstringBetween(":", ":"));
        Assert.AreEqual(Base, Base.SubstringBetween("Asdfasdfasd", "asdfasdfsadf"));

        Assert.AreEqual("File.txt", "path/To/File.txt".SubstringAfterLast("/", StringComparison.OrdinalIgnoreCase));
        Assert.AreEqual("WORLD", "Hello[WORLD]Bye".SubstringBetween("[", "]", StringComparison.OrdinalIgnoreCase));
    }
}
