using FakeItEasy;
using FluentAssertions;
using NUnit.Framework;

namespace Advanced.Classwork.ThingCache;

[TestFixture]
public class ThingCache_Should
{
    private IThingService thingService;
    private ThingCache thingCache;

    private const string thingId1 = "TheDress";
    private Thing thing1 = new Thing(thingId1);

    private const string thingId2 = "CoolBoots";
    private Thing thing2 = new Thing(thingId2);

    // Метод, помеченный атрибутом SetUp, выполняется перед каждым тестов
    [SetUp]
    public void SetUp()
    {
        //thingService = A...
        thingService = A.Fake<IThingService>();
        thingCache = new ThingCache(thingService);
    }


    // Пример теста
    [Test]
    public void GiveMeAGoodNamePlease()
    {
        //Arrange
        const string thingId = "1";
        var thing = new Thing(thingId);
        A.CallTo(() => thingService.TryRead(thingId, out thing)).Returns(true);

        //Act
        var actualThing = thingCache.Get(thingId);

        //Assert
        actualThing.Should().BeEquivalentTo(thing);
        A.CallTo(() => thingService.TryRead(thingId, out thing)).MustHaveHappened();
    }


    [Test]
    public void GiveCachedValue_OnSecondRequest()
    {
        //Arrange
        const string thingId = "1";
        var thing = new Thing(thingId);
        A.CallTo(() => thingService.TryRead(thingId, out thing)).Returns(true).Once();

        //Act
        var actualThing = thingCache.Get(thingId);
        var actualThingSecond = thingCache.Get(thingId);

        //Assert

        actualThing.Should().Be(thing);
        actualThingSecond.Should().Be(thing);
        A.CallTo(() => thingService.TryRead(thingId, out thing)).MustHaveHappenedOnceExactly();
    }


    [Test]
    public void Cache_ReturnNull_WhenServiceIsEmpty()
    {
        //Arrange
        const string thingId = "1";
        Thing thing;
        A.CallTo(() => thingService.TryRead(thingId1, out thing)).Returns(false);

        //Act
        var actualThing = thingCache.Get(thingId);


        //Assert
        actualThing.Should().BeNull();
        A.CallTo(() => thingService.TryRead(thingId, out thing)).MustHaveHappenedOnceExactly();
    }


    [Test]
    public void CacheWorks_OnMultipleTargets()
    {
        //Arrange
        const string thingIdOne = "1";
        const string thingIdTwo = "2";

        var thingOne = new Thing(thingIdOne);
        var thingTwo = new Thing(thingIdTwo);
        A.CallTo(() => thingService.TryRead(thingIdOne, out thingOne)).Returns(true).Once();
        A.CallTo(() => thingService.TryRead(thingIdTwo, out thingTwo)).Returns(true).Once();

        //Act
        var actualThingOneFirstCall = thingCache.Get(thingIdOne);
        var actualThingTwoFirstCall = thingCache.Get(thingIdTwo);
        var actualThingOneSecondCall = thingCache.Get(thingIdOne);


        //Assert
        actualThingOneFirstCall.Should().BeEquivalentTo(thingOne);
        actualThingTwoFirstCall.Should().BeEquivalentTo(thingTwo);
        actualThingOneSecondCall.Should().BeEquivalentTo(thingOne);
        A.CallTo(() => thingService.TryRead(thingIdOne, out thingOne)).MustHaveHappenedOnceExactly();
        A.CallTo(() => thingService.TryRead(thingIdTwo, out thingTwo)).MustHaveHappenedOnceExactly();
    }


    [Test]
    public void CacheCallsToService_IfNotFoundByTheFirstTry()
    {
        //Arrange
        A.CallTo(() => thingService.TryRead(thingId1, out thing1)).Returns(false);

        //Act
        var firstCall = thingCache.Get(thingId1);
        var secondCall = thingCache.Get(thingId1);

        //Assert
        A.CallTo(() => thingService.TryRead(thingId1, out thing1)).MustHaveHappened(2, Times.Exactly);
    }


    //todo: закэшировав значение, из кэша возвращается тот же самый объект, который был закэширован.

    /** Проверки в тестах
     * Assert.AreEqual(expectedValue, actualValue);
     * actualValue.Should().Be(expectedValue);
     */

    /** Синтаксис AAA
     * Arrange:
     * var fake = A.Fake<ISomeService>();
     * A.CallTo(() => fake.SomeMethod(...)).Returns(true);
     * Assert:
     * var value = "42";
     * A.CallTo(() => fake.TryRead(id, out value)).MustHaveHappened();
     */

    /** Синтаксис out
     * var value = "42";
     * string _;
     * A.CallTo(() => fake.TryRead(id, out _)).Returns(true)
     *     .AssignsOutAndRefParameters(value);
     * A.CallTo(() => fake.TryRead(id, out value)).Returns(true);
     */

    /** Синтаксис Repeat
     * var value = "42";
     * A.CallTo(() => fake.TryRead(id, out value))
     *     .MustHaveHappened(Repeated.Exactly.Twice)
     */
}