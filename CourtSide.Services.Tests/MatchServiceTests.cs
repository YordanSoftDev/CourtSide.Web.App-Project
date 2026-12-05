namespace CourtSide.Services.Tests
{
    using AutoMapper;

    using Microsoft.Extensions.Logging;

    using Moq;
    using MockQueryable;

    using CourtSide.Common.MatchEnumerations;
    using CourtSide.Data.Repository.Contracts;
    using CourtSide.Services.Core.Contracts;
    using CourtSide.Services.Core.Services;
    using CourtSide.ViewModels.Matches;

    using Match = CourtSide.Data.Models.Match;

    [TestFixture]
    public class MatchServiceTests
    {
        private Mock<IMapper> mapper = null!;
        private Mock<IPlayerService> playerService = null!;
        private Mock<ITournamentService> tournamentService = null!;
        private Mock<ICourtService> courtService = null!;
        private Mock<IMatchRepository> matchRepository = null!;
        private Mock<ILogger<MatchService>> logger = null!;
        private MatchService service = null!;

        [SetUp]
        public void Setup()
        {
            this.mapper = new Mock<IMapper>();
            this.playerService = new Mock<IPlayerService>();
            this.tournamentService = new Mock<ITournamentService>();
            this.courtService = new Mock<ICourtService>();
            this.matchRepository = new Mock<IMatchRepository>();
            this.logger = new Mock<ILogger<MatchService>>();
            this.service = new MatchService(
                this.mapper.Object,
                this.playerService.Object,
                this.tournamentService.Object,
                this.courtService.Object,
                this.matchRepository.Object,
                this.logger.Object);
        }

        [Test]
        public async Task CreateMatchAsync_AddsMappedMatchAndReturnsItsId()
        {
            MatchFormViewModel form = new();
            Match match = CreateMatch(Guid.NewGuid());
            this.mapper.Setup(mapper => mapper.Map<Match>(form)).Returns(match);
            this.matchRepository.Setup(repository => repository.AddAsync(match)).Returns(Task.CompletedTask);
            this.matchRepository.Setup(repository => repository.SaveChangesAsync()).ReturnsAsync(1);

            Guid result = await this.service.CreateMatchAsync(form);

            Assert.That(result, Is.EqualTo(match.Id));
            this.matchRepository.Verify(repository => repository.AddAsync(match), Times.Once);
            this.matchRepository.Verify(repository => repository.SaveChangesAsync(), Times.Once);
        }

        [Test]
        public async Task UpdateMatchAsync_WhenMatchExists_MapsChangesAndSaves()
        {
            Guid matchId = Guid.NewGuid();
            Match match = CreateMatch(matchId);
            MatchFormViewModel form = new();
            this.matchRepository.Setup(repository => repository.All())
                .Returns(new[] { match }.BuildMock());
            this.mapper.Setup(mapper => mapper.Map(form, match)).Returns(match);
            this.matchRepository.Setup(repository => repository.SaveChangesAsync()).ReturnsAsync(1);

            bool result = await this.service.UpdateMatchAsync(matchId, form);

            Assert.That(result, Is.True);
            this.mapper.Verify(mapper => mapper.Map(form, match), Times.Once);
            this.matchRepository.Verify(repository => repository.SaveChangesAsync(), Times.Once);
        }

        [Test]
        public async Task UpdateMatchAsync_WhenMatchDoesNotExist_ReturnsFalseWithoutSaving()
        {
            this.matchRepository.Setup(repository => repository.All())
                .Returns(Array.Empty<Match>().BuildMock());

            bool result = await this.service.UpdateMatchAsync(Guid.NewGuid(), new MatchFormViewModel());

            Assert.That(result, Is.False);
            this.mapper.Verify(mapper => mapper.Map(It.IsAny<MatchFormViewModel>(), It.IsAny<Match>()), Times.Never);
            this.matchRepository.Verify(repository => repository.SaveChangesAsync(), Times.Never);
        }

        [Test]
        public async Task SoftDeleteMatchAsync_WhenMatchExists_SoftDeletesAndSaves()
        {
            Guid matchId = Guid.NewGuid();
            Match match = CreateMatch(matchId);
            this.matchRepository.Setup(repository => repository.AllWithDeleted())
                .Returns(new[] { match }.BuildMock());
            this.matchRepository.Setup(repository => repository.SaveChangesAsync()).ReturnsAsync(1);

            bool result = await this.service.SoftDeleteMatchAsync(matchId);

            Assert.That(result, Is.True);
            this.matchRepository.Verify(repository => repository.SoftDelete(match), Times.Once);
            this.matchRepository.Verify(repository => repository.SaveChangesAsync(), Times.Once);
        }

        [Test]
        public async Task SoftDeleteMatchAsync_WhenMatchIsAlreadyDeleted_ReturnsTrueWithoutSavingAgain()
        {
            Guid matchId = Guid.NewGuid();
            Match match = CreateMatch(matchId, isDeleted: true);
            this.matchRepository.Setup(repository => repository.AllWithDeleted())
                .Returns(new[] { match }.BuildMock());

            bool result = await this.service.SoftDeleteMatchAsync(matchId);

            Assert.That(result, Is.True);
            this.matchRepository.Verify(repository => repository.SoftDelete(It.IsAny<Match>()), Times.Never);
            this.matchRepository.Verify(repository => repository.SaveChangesAsync(), Times.Never);
        }

        [Test]
        public async Task SoftDeleteMatchAsync_WhenMatchDoesNotExist_ReturnsFalseWithoutSaving()
        {
            this.matchRepository.Setup(repository => repository.AllWithDeleted())
                .Returns(Array.Empty<Match>().BuildMock());

            bool result = await this.service.SoftDeleteMatchAsync(Guid.NewGuid());

            Assert.That(result, Is.False);
            this.matchRepository.Verify(repository => repository.SaveChangesAsync(), Times.Never);
        }

        [Test]
        public async Task HardDeleteMatchAsync_WhenMatchExists_RemovesAndSaves()
        {
            Guid matchId = Guid.NewGuid();
            Match match = CreateMatch(matchId);
            this.matchRepository.Setup(repository => repository.AllWithDeleted())
                .Returns(new[] { match }.BuildMock());
            this.matchRepository.Setup(repository => repository.SaveChangesAsync()).ReturnsAsync(1);

            bool result = await this.service.HardDeleteMatchAsync(matchId);

            Assert.That(result, Is.True);
            this.matchRepository.Verify(repository => repository.Remove(match), Times.Once);
            this.matchRepository.Verify(repository => repository.SaveChangesAsync(), Times.Once);
        }

        [Test]
        public async Task HardDeleteMatchAsync_WhenMatchDoesNotExist_ReturnsFalseWithoutSaving()
        {
            this.matchRepository.Setup(repository => repository.AllWithDeleted())
                .Returns(Array.Empty<Match>().BuildMock());

            bool result = await this.service.HardDeleteMatchAsync(Guid.NewGuid());

            Assert.That(result, Is.False);
            this.matchRepository.Verify(repository => repository.Remove(It.IsAny<Match>()), Times.Never);
            this.matchRepository.Verify(repository => repository.SaveChangesAsync(), Times.Never);
        }

        private static Match CreateMatch(Guid id, bool isDeleted = false)
        {
            return new Match
            {
                Id = id,
                FirstPlayerId = Guid.NewGuid(),
                SecondPlayerId = Guid.NewGuid(),
                DateTime = new DateTime(2026, 1, 1),
                MatchStatus = MatchStatus.Scheduled,
                MatchRound = MatchRound.Final,
                CourtId = Guid.NewGuid(),
                CourtSurface = CourtSurface.Hard,
                CourtEnvironment = CourtEnvironment.Outdoor,
                VenueId = Guid.NewGuid(),
                TournamentId = Guid.NewGuid(),
                IsDeleted = isDeleted,
            };
        }
    }
}
