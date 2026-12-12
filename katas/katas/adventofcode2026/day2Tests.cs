namespace katas.AOC2026.Day2
{
    using NUnit.Framework;
    [TestFixture]
    class Tests
    {
        [TestCase("roygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbv","obbvb", 16)]
        [TestCase("roygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbv","roygbv", 11)]
        [TestCase("roygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbv","vbgyor", 30)]
        [TestCase("roygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbv","vvvvvv", 35)]
        [TestCase(
            "roygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbv",
            "boborroboovbrvbyyvorbbbboyoobrvrovyrrvyryoyrbooyyyvbyyorvyboyovroyvoroyyoyrvbbyyvooybyrvbobrbobvbyrbbbyyyoovyrbryoyrrovbbvybbyobryovybovryobryoyryyyyyvyyyvrbbyyobvyoyvyyyvyybbrrryybrvvbyyrrrybvbybobyyryybyyyorvryobrbryvrorrovvbrorooyrroybyrbobbyrbrbbyybvobyrybyobbbryyorbyobbbbbbvorrbrrrvryvybrybbrrbbrrryoyryorrrbrvrrybrbyorrooborrryobryvybryyroyoybyyoboboryryobvyroybyvyyorryroyyyyyrobryoyvyoovroryoooyyrooobbvyrvyyborbyyyorrorbobbovbroyyyryvbryboyoyyyoovrbrrvbyyrorvrbyyyvoyybryoybbrovyryyvobybryovyrrryyvrrbryyybbyyrroyvroboybyryboyyoryyrbyvbrvbybryboryvybvyyvooyrryyyvvyrbyoyrbyobryvbyoybvbbyrrrybovbbrybrrvybvbvorrooborbbobyrryvyvbbyyvbrbrboyrovbyyrbbryobroyyyobrvyvvyovyryrbrovvyyoyybyooryvobborbvoybyybyoyovrbyryyrrobybbyooryvoyyooyoryryoyoryyyyyrrobyvyoyyorvrobyyrvyoyooyyyrvobyyvrbbovvoyrboybbyyyyrryyorobyyrbrrbbbrrbbvybovrooyryvyoryoybryvryyboovryorobrrvyboyrovbobyyrvrobryvbyryybooorryvybvybvobyrbryrryyrby",
            3362)]
        public void RobothPathTest(string map, string program, int distance)
        {
            Assert.That(Day2.RobotPath(map, program), Is.EqualTo(distance));
        }
    }
}