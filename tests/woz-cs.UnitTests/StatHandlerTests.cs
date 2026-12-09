using cs.Entities;

namespace woz_cs.UnitTests;

[TestFixture]
public class StatHandlerTests
{
    [TestFixture]
    public class ChangeStat
    {
        #region Normale værdier
        [Test]
        public void Omdømme_Plus10_GiverOmdømme10()
        {
            // Arrange
            StatHandler stats = new StatHandler();

            // Act
            stats.ChangeStat(Stat.Omdømme, 10);

            // Assert
            Assert.That(stats.GetStat(Stat.Omdømme), Is.EqualTo(10));
        }

        [Test]
        public void Ansvarlighed_Minus15_GiverAnsvarlighedMinus15()
        {
            // Arrange
            StatHandler stats = new StatHandler();

            // Act
            stats.ChangeStat(Stat.Ansvarlighed, -15);

            // Assert
            Assert.That(stats.GetStat(Stat.Ansvarlighed), Is.EqualTo(-15));
        }

        [Test]
        public void Kapital_Plus50_GiverKapital150()
        {
            // Arrange
            StatHandler stats = new StatHandler();

            // Act
            stats.ChangeStat(Stat.Kapital, 50);

            // Assert
            Assert.That(stats.GetStat(Stat.Kapital), Is.EqualTo(150));
        }
        #endregion

        #region Grænser
        [Test]
        public void Ansvarlighed_Minus150_GiverAnsvarlighedMinus100()
        {
            // Arrange
            StatHandler stats = new StatHandler();

            // Act
            stats.ChangeStat(Stat.Ansvarlighed, -150);

            // Assert
            Assert.That(stats.GetStat(Stat.Ansvarlighed), Is.EqualTo(-100));
        }

        [Test]
        public void Omdømme_Plus120_GiverOmdømme100()
        {
            // Arrange
            StatHandler stats = new StatHandler();

            // Act
            stats.ChangeStat(Stat.Omdømme, 120);

            // Assert
            Assert.That(stats.GetStat(Stat.Omdømme), Is.EqualTo(100));
        }

        [Test]
        public void Kapital_Minus150_GiverKapitalMinus50()
        {
            // Arrange
            StatHandler stats = new StatHandler();

            // Act
            stats.ChangeStat(Stat.Kapital, -150);

            // Assert
            Assert.That(stats.GetStat(Stat.Kapital), Is.EqualTo(-50));
        }
        #endregion
    }

    [TestFixture]
    public class SetStat
    {
        [Test]
        public void Ansvarlighed_40_GiverAnsvarlighed40()
        {
            // Arrange
            StatHandler stats = new StatHandler();

            // Act
            stats.SetStat(Stat.Ansvarlighed, 40);

            // Assert
            Assert.That(stats.GetStat(Stat.Ansvarlighed), Is.EqualTo(40));
        }
    }
}